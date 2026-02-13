import type { FileSystemItem } from '../models/fileSystem'

const baseUrl = ''

async function handleResponse<T>(response: Response): Promise<T> {
  if (response.ok) {
    const text = await response.text()
    if (!text) {
      return undefined as T
    }

    return JSON.parse(text) as T
  }

  const error = await response.json().catch(() => null)
  const message = error && typeof error.message === 'string' ? error.message : 'Неизвестная ошибка'
  throw new Error(message)
}

export async function getDrives(): Promise<string[]> {
  const response = await fetch(`${baseUrl}/api/fs/drives`)
  return handleResponse<string[]>(response)
}

export async function getItems(path: string): Promise<FileSystemItem[]> {
  const url = new URL(`${baseUrl}/api/fs/list`, window.location.origin)
  url.searchParams.set('path', path)

  const response = await fetch(url.toString())
  return handleResponse<FileSystemItem[]>(response)
}

export async function copyItems(sourcePaths: string[], targetDirectory: string): Promise<void> {
  const response = await fetch(`${baseUrl}/api/fs/copy`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ sourcePaths, targetDirectory })
  })

  await handleResponse<void>(response)
}

export async function moveItems(sourcePaths: string[], targetDirectory: string): Promise<void> {
  const response = await fetch(`${baseUrl}/api/fs/move`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ sourcePaths, targetDirectory })
  })

  await handleResponse<void>(response)
}

export async function deleteItems(paths: string[], recursive: boolean): Promise<void> {
  const response = await fetch(`${baseUrl}/api/fs/delete`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ paths, recursive })
  })

  await handleResponse<void>(response)
}
