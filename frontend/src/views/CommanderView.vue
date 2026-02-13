<template>
  <div class="commander-root">
    <div class="panels">
      <CommanderPanel
        title="Левая панель"
        :drives="drives"
        :current-drive="left.currentDrive"
        :current-path="left.currentPath"
        :items="left.items"
        :selected-paths="left.selectedPaths"
        :is-active="activePanel === 'left'"
        @update:current-drive="updateDrive('left', $event)"
        @update:current-path="updatePath('left', $event)"
        @update:selected-paths="updateSelection('left', $event)"
        @activate="setActivePanel('left')"
      />
      <CommanderPanel
        title="Правая панель"
        :drives="drives"
        :current-drive="right.currentDrive"
        :current-path="right.currentPath"
        :items="right.items"
        :selected-paths="right.selectedPaths"
        :is-active="activePanel === 'right'"
        @update:current-drive="updateDrive('right', $event)"
        @update:current-path="updatePath('right', $event)"
        @update:selected-paths="updateSelection('right', $event)"
        @activate="setActivePanel('right')"
      />
    </div>
    <ActionBar
      :can-copy="canCopy"
      :can-move="canMove"
      :can-delete="canDelete"
      :is-busy="isBusy"
      @copy="handleCopy"
      @move="handleMove"
      @delete="handleDelete"
    />
  </div>
</template>

<script setup lang="ts">
import { onMounted, reactive, ref, computed } from 'vue'
import CommanderPanel from '../components/CommanderPanel.vue'
import ActionBar from '../components/ActionBar.vue'
import type { FileSystemItem } from '../models/fileSystem'
import { getDrives, getItems, copyItems, moveItems, deleteItems } from '../api/fileSystemApi'

type PanelKey = 'left' | 'right'

interface PanelState {
  currentDrive: string
  currentPath: string
  items: FileSystemItem[]
  selectedPaths: string[]
}

const drives = ref<string[]>([])
const activePanel = ref<PanelKey>('left')
const isBusy = ref(false)

const left = reactive<PanelState>({
  currentDrive: '',
  currentPath: '',
  items: [],
  selectedPaths: []
})

const right = reactive<PanelState>({
  currentDrive: '',
  currentPath: '',
  items: [],
  selectedPaths: []
})

const panels: Record<PanelKey, PanelState> = {
  left,
  right
}

// По умолчанию операции выполняются из активной панели в неактивную.
const canCopy = computed(
  () => !isBusy.value && getActivePanel().selectedPaths.length > 0 && getTargetPanel().currentPath !== ''
)
const canMove = computed(() => canCopy.value)
const canDelete = computed(() => !isBusy.value && getActivePanel().selectedPaths.length > 0)

function getActivePanel(): PanelState {
  return panels[activePanel.value]
}

function getTargetPanel(): PanelState {
  return activePanel.value === 'left' ? right : left
}

function setActivePanel(panel: PanelKey): void {
  activePanel.value = panel
}

async function loadDrives(): Promise<void> {
  drives.value = await getDrives()

  if (drives.value.length > 0) {
    const firstDrive = drives.value[0]!
    await Promise.all([
      changeDriveInternal('left', firstDrive),
      changeDriveInternal('right', firstDrive)
    ])
  }
}

async function changeDriveInternal(panelKey: PanelKey, drive: string): Promise<void> {
  const panel = panels[panelKey]
  panel.currentDrive = drive
  panel.currentPath = drive
  panel.selectedPaths = []
  panel.items = await getItems(panel.currentPath)
}

async function updateDrive(panelKey: PanelKey, drive: string): Promise<void> {
  await changeDriveInternal(panelKey, drive)
}

async function updatePath(panelKey: PanelKey, path: string): Promise<void> {
  const panel = panels[panelKey]
  panel.currentPath = path
  panel.selectedPaths = []
  panel.items = await getItems(panel.currentPath)
}

function updateSelection(panelKey: PanelKey, selected: string[]): void {
  panels[panelKey].selectedPaths = selected
}

async function handleCopy(): Promise<void> {
  if (isBusy.value) {
    return
  }

  const source = getActivePanel()
  const target = getTargetPanel()

  if (source.selectedPaths.length === 0 || target.currentPath === '') {
    return
  }

  isBusy.value = true

  try {
    await copyItems(source.selectedPaths, target.currentPath)
    await refreshBothPanels()
  } catch (error) {
    const message = error instanceof Error ? error.message : 'Неизвестная ошибка'
    window.alert(message)
  } finally {
    isBusy.value = false
  }
}

async function handleMove(): Promise<void> {
  if (isBusy.value) {
    return
  }

  const source = getActivePanel()
  const target = getTargetPanel()

  if (source.selectedPaths.length === 0 || target.currentPath === '') {
    return
  }

  isBusy.value = true

  try {
    await moveItems(source.selectedPaths, target.currentPath)
    await refreshBothPanels()
  } catch (error) {
    const message = error instanceof Error ? error.message : 'Неизвестная ошибка'
    window.alert(message)
  } finally {
    isBusy.value = false
  }
}

async function handleDelete(): Promise<void> {
  if (isBusy.value) {
    return
  }

  const source = getActivePanel()

  if (source.selectedPaths.length === 0) {
    return
  }

  const selectedItems = source.items.filter(item => source.selectedPaths.includes(item.fullPath))
  const selectedDirectories = selectedItems.filter(item => item.isDirectory)

  let recursive = false

  if (selectedDirectories.length === 0) {
    const confirmFiles = window.confirm('Удалить выбранные файлы?')
    if (!confirmFiles) {
      return
    }
  } else {
    const directoryContents = await Promise.all(selectedDirectories.map(dir => getItems(dir.fullPath)))
    const hasNonEmptyDirectory = directoryContents.some(items => items.length > 0)

    if (hasNonEmptyDirectory) {
      const confirmRecursive = window.confirm('Некоторые из выбранных директорий не пустые. Удалить их рекурсивно?')
      if (!confirmRecursive) {
        return
      }
      recursive = true
    } else {
      const confirmEmpty = window.confirm('Удалить выбранные (пустые) директории и файлы?')
      if (!confirmEmpty) {
        return
      }
    }
  }

  isBusy.value = true

  try {
    await deleteItems(source.selectedPaths, recursive)
    await refreshBothPanels()
  } catch (error) {
    const message = error instanceof Error ? error.message : 'Неизвестная ошибка'
    window.alert(message)
  } finally {
    isBusy.value = false
  }
}

async function refreshBothPanels(): Promise<void> {
  left.selectedPaths = []
  right.selectedPaths = []
  left.items = await getItems(left.currentPath)
  right.items = await getItems(right.currentPath)
}

onMounted(async () => {
  await loadDrives()
})
</script>

<style scoped>
.commander-root {
  display: flex;
  flex-direction: column;
  height: 100vh;
}

.panels {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 8px;
  padding: 8px;
  flex: 1 1 auto;
  overflow: hidden;
}
</style>

