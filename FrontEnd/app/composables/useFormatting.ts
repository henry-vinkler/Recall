export default function useFormatting() {
  const trimText = (text?: string, maxLength = 40) => {
    if (!text) return ''
    if (text.length <= maxLength) return text
    return text.slice(0, maxLength) + '...'
  }
  return { trimText }
}
