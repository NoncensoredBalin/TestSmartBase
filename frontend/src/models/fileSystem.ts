export interface FileSystemItem {
  name: string
  fullPath: string
  isDirectory: boolean
  sizeBytes: number | null
  sizeHuman: string
  lastWriteTime: string
}

