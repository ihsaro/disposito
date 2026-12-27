// Hands the items checked in the list over to the actions of the selection bar.
// Listens to the whole document, as the page is updated in place while navigating.
const getBoxes = () => [...document.querySelectorAll('[data-select]')]

const update = () => {
  const bar = document.querySelector('[data-selection]')
  if (!bar) return

  const boxes = getBoxes()
  const selected = boxes.filter(box => box.checked)
  const getIds = boxes => boxes.map(box => box.value).join()
  const itemIds = getIds(selected)
  const isApproved = box => 'approved' in box.dataset
  const find = name => bar.querySelector(`[data-selection-${name}]`)

  const all = find('all')
  all.checked = selected.length === boxes.length
  all.indeterminate = selected.length > 0 && !all.checked
  find('count').textContent = selected.length > 0 ? `${selected.length} selected` : 'Select all'

  // Stays disabled while the form it belongs to is being handled.
  const isBusy = button => 'busy' in button.dataset

  const download = find('download')
  download.value = itemIds
  download.disabled = isBusy(download) || selected.length === 0

  // The others are only there if the page has items for them, and enabled if the selection has any.
  // Guests can select the photos of others too, but only delete their own ones.
  const remove = find('delete')
  if (remove) {
    const deletable = selected.filter(box => 'deletable' in box.dataset)
    remove.dataset.confirmValue = getIds(deletable)
    remove.disabled = deletable.length === 0
  }

  const approve = find('approve')
  if (approve) {
    approve.value = itemIds
    approve.disabled = isBusy(approve) || selected.every(isApproved)
  }

  const revoke = find('revoke')
  if (revoke) {
    revoke.value = itemIds
    revoke.disabled = isBusy(revoke) || !selected.some(isApproved)
  }
}

// Selecting a text by dragging over it ends with a click as well, without being meant as one.
let pressed
const isDrag = ({ clientX, clientY }) =>
  pressed && Math.hypot(clientX - pressed.clientX, clientY - pressed.clientY) > 4

const checkAll = isChecked => {
  for (const box of getBoxes()) box.checked = isChecked
  update()
}

document.addEventListener('change', ({ target }) => {
  if (target.matches('[data-select]')) update()
  if (target.matches('[data-selection-all]')) checkAll(target.checked)
})

document.addEventListener('mousedown', event => {
  pressed = event
})

document.addEventListener('click', event => {
  const { target } = event

  // Only the empty space of an item, as its picture, texts and buttons are elements of their own.
  if (target.matches('.frame, .frame-body, .frame-details, .frame-actions') && !isDrag(event))
    target.closest('.frame').querySelector('[data-select]').click()
})

// Updating the page in place reuses its boxes for other items, which nobody checked.
Blazor.addEventListener('enhancedload', () => checkAll(false))
document.addEventListener('released', update)
update()
