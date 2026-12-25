// Tells a dialog shared by several items which ones it was opened for, and shows them there.
// Listens to the whole document, as the page is updated in place while navigating.
const maxThumbnails = 4

document.addEventListener('click', ({ target }) => {
  const trigger = target.closest('[data-confirm-value]')
  if (!trigger) return

  const dialog = document.querySelector(trigger.dataset.bsTarget)
  const itemIds = trigger.dataset.confirmValue.split(',')

  dialog.querySelector('[name="ConfirmValue"]').value = itemIds.join()
  dialog.querySelector('.dialog-title').textContent = itemIds.length === 1
    ? 'Delete this upload?'
    : `Delete ${itemIds.length} uploads?`

  const thumbnails = itemIds.slice(0, maxThumbnails).map(itemId =>
    document.querySelector(`.frame:has([data-select][value="${itemId}"]) .thumbnail`).cloneNode(true)
  )
  dialog.querySelector('[data-confirm-preview]').replaceChildren(...thumbnails)
})

// Closes the dialog without waiting for it to fade out. Updating the page in place before that is
// over would leave it impossible to click on anything.
document.addEventListener('submit', ({ target }) => {
  if (target.matches('dialog form[data-enhance]')) target.closest('dialog').close()
})
