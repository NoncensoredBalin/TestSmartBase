<template>
  <div class="action-bar">
    <button type="button" :disabled="!canCopy || isBusy" @click="$emit('copy')">Копировать</button>
    <button type="button" :disabled="!canMove || isBusy" @click="$emit('move')">Переместить</button>
    <button type="button" :disabled="!canDelete || isBusy" @click="$emit('delete')">Удалить</button>
  </div>
</template>

<script setup lang="ts">
interface Props {
  canCopy: boolean
  canMove: boolean
  canDelete: boolean
  isBusy: boolean
}

defineProps<Props>()

defineEmits<{
  copy: []
  move: []
  delete: []
}>()
</script>

<style scoped>
.action-bar {
  display: flex;
  gap: 8px;
  padding: 8px;
  border-top: 1px solid #444;
  background-color: #111827;
}
</style>

