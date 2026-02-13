<template>
  <div class="panel" @click="onActivate">
    <div class="panel-header">
      <select v-model="localDrive" @change="onDriveChange">
        <option v-for="drive in drives" :key="drive" :value="drive">
          {{ drive }}
        </option>
      </select>
      <input class="path-input" type="text" :value="currentPath" readonly />
      <button type="button" class="up-button" title="Вверх" @click.stop="goUp">⬆</button>
    </div>
    <div class="panel-body">
      <table class="file-table">
        <thead>
          <tr>
            <th></th>
            <th @click="sortBy('name')" class="sortable">
              Имя
            </th>
            <th @click="sortBy('size')" class="sortable">
              Размер
            </th>
            <th @click="sortBy('date')" class="sortable">
              Изменён
            </th>
          </tr>
        </thead>
        <tbody>
          <tr
            v-for="item in sortedItems"
            :key="item.fullPath"
            :class="{ selected: isSelected(item.fullPath) }"
            @click.stop="toggleSelect(item.fullPath)"
            @dblclick.stop="openItem(item)"
          >
            <td class="icon-cell">
              <span>{{ getIcon(item) }}</span>
            </td>
            <td>{{ item.name }}</td>
            <td class="size-cell">{{ item.sizeHuman }}</td>
            <td class="date-cell">{{ item.lastWriteTime }}</td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import type { FileSystemItem } from '../models/fileSystem'

interface Props {
  title: string
  drives: string[]
  currentDrive: string
  currentPath: string
  items: FileSystemItem[]
  selectedPaths: string[]
  isActive: boolean
}

const props = defineProps<Props>()

const emit = defineEmits<{
  'update:current-drive': [value: string]
  'update:current-path': [value: string]
  'update:selected-paths': [value: string[]]
  activate: []
}>()

const localDrive = ref(props.currentDrive)

watch(
  () => props.currentDrive,
  value => {
    localDrive.value = value
  }
)

const selectedSet = computed(() => new Set(props.selectedPaths))

const sortKey = ref<'name' | 'size' | 'date'>('name')
const sortDirection = ref<'asc' | 'desc'>('asc')

const sortedItems = computed(() => {
  const itemsCopy = [...props.items]

  itemsCopy.sort((a, b) => {
    // Сначала группируем: директории отдельно от файлов (директории выше файлов).
    if (a.isDirectory !== b.isDirectory) {
      return a.isDirectory ? -1 : 1
    }

    if (sortKey.value === 'name') {
      const an = a.name.toLocaleLowerCase()
      const bn = b.name.toLocaleLowerCase()
      if (an < bn) {
        return sortDirection.value === 'asc' ? -1 : 1
      }
      if (an > bn) {
        return sortDirection.value === 'asc' ? 1 : -1
      }
      return 0
    }

    if (sortKey.value === 'size') {
      const as = a.sizeBytes ?? 0
      const bs = b.sizeBytes ?? 0
      if (as < bs) {
        return sortDirection.value === 'asc' ? -1 : 1
      }
      if (as > bs) {
        return sortDirection.value === 'asc' ? 1 : -1
      }
      return 0
    }

    // sortKey === 'date'
    const ad = parseDate(a.lastWriteTime)
    const bd = parseDate(b.lastWriteTime)
    if (ad < bd) {
      return sortDirection.value === 'asc' ? -1 : 1
    }
    if (ad > bd) {
      return sortDirection.value === 'asc' ? 1 : -1
    }
    return 0
  })

  return itemsCopy
})

function isSelected(path: string): boolean {
  return selectedSet.value.has(path)
}

function onActivate(): void {
  emit('activate')
}

function onDriveChange(): void {
  emit('update:current-drive', localDrive.value)
}

function goUp(): void {
  const path = props.currentPath

  if (!path) {
    return
  }

  const trimmed = path.endsWith('\\') ? path.slice(0, -1) : path
  const lastSeparator = trimmed.lastIndexOf('\\')

  if (lastSeparator <= 0) {
    emit('update:current-path', props.currentDrive)
    return
  }

  const parent = trimmed.slice(0, lastSeparator + 1)
  emit('update:current-path', parent)
}

function toggleSelect(path: string): void {
  emit('activate')

  const set = new Set(props.selectedPaths)

  if (set.has(path)) {
    set.delete(path)
  } else {
    set.add(path)
  }

  emit('update:selected-paths', Array.from(set))
}

function openItem(item: FileSystemItem): void {
  if (!item.isDirectory) {
    return
  }

  emit('update:current-path', item.fullPath)
}

function sortBy(key: 'name' | 'size' | 'date'): void {
  if (sortKey.value === key) {
    sortDirection.value = sortDirection.value === 'asc' ? 'desc' : 'asc'
  } else {
    sortKey.value = key
    sortDirection.value = 'asc'
  }
}

function getIcon(item: FileSystemItem): string {
  if (item.isDirectory) {
    return '📁'
  }

  const dotIndex = item.name.lastIndexOf('.')
  const extension = dotIndex >= 0 ? item.name.slice(dotIndex + 1).toLowerCase() : ''

  if (['txt', 'md', 'rtf', 'log'].includes(extension)) {
    return '📄'
  }

  if (['png', 'jpg', 'jpeg', 'gif', 'bmp', 'webp'].includes(extension)) {
    return '🖼️'
  }

  if (['mp3', 'wav', 'flac', 'ogg', 'm4a', 'aac'].includes(extension)) {
    return '🎵'
  }

  if (['mp4', 'avi', 'mkv', 'mov', 'wmv', 'webm'].includes(extension)) {
    return '🎬'
  }

  if (['exe', 'bat', 'cmd', 'msi'].includes(extension)) {
    return '⚙️'
  }

  return '❓'
}

function parseDate(value: string): number {
  // Ожидаемый формат: dd.MM.yyyy HH:mm:ss
  const [datePart, timePart] = value.split(' ')
  if (!datePart || !timePart) {
    return 0
  }

  const [dayStr, monthStr, yearStr] = datePart.split('.')
  const [hoursStr, minutesStr, secondsStr] = timePart.split(':')

  const day = Number(dayStr)
  const month = Number(monthStr)
  const year = Number(yearStr)
  const hours = Number(hoursStr)
  const minutes = Number(minutesStr)
  const seconds = Number(secondsStr)

  if (
    Number.isNaN(day) ||
    Number.isNaN(month) ||
    Number.isNaN(year) ||
    Number.isNaN(hours) ||
    Number.isNaN(minutes) ||
    Number.isNaN(seconds)
  ) {
    return 0
  }

  const result = new Date(year, month - 1, day, hours, minutes, seconds)
  return result.getTime()
}
</script>

<style scoped>
.panel {
  display: flex;
  flex-direction: column;
  border: 1px solid #a0a0a0;
  border-radius: 3px;
  overflow: hidden;
  background-color: #ffffff;
}

.panel-header {
  display: flex;
  gap: 4px;
  padding: 4px;
  background-color: #0a246a;
  color: #ffffff;
}

.up-button {
  width: 32px;
  padding: 0;
}

.path-input {
  flex: 1 1 auto;
}

.panel-body {
  flex: 1 1 auto;
  overflow: auto;
}

.file-table {
  width: 100%;
  border-collapse: collapse;
  font-size: 13px;
}

.file-table th,
.file-table td {
  padding: 2px 4px;
  border-bottom: 1px solid #d4d0c8;
}

.file-table thead {
  background-color: #d4d0c8;
}

.file-table thead th {
  position: sticky;
  top: 0;
  z-index: 1;
  background-color: #d4d0c8;
}

.file-table tr.selected {
  background-color: #c0dfff;
}

.sortable {
  cursor: pointer;
}

.icon-cell {
  width: 24px;
}

.size-cell {
  width: 90px;
  text-align: right;
}

.date-cell {
  width: 150px;
}
</style>

