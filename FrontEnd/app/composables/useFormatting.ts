import { useDateFormat } from '#imports'

function useTextTrimming() {
  const trimText = (text?: string, maxLength = 40) => {
    if (!text) return ''
    if (text.length <= maxLength) return text
    return text.slice(0, maxLength) + '...'
  }
  return { trimText }
}

function useDate(date: Date | string | undefined) {
  return useDateFormat(new Date(date || ''), 'DD.MM.YYYY')
}

export { useTextTrimming, useDate }
