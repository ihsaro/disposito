// Enables the fields that only matter while a checkbox is on (data-on-with), or while it is off
// (data-off-with), each being given the id of that checkbox. Disabled fields aren't sent.
// Listens to the whole document, as the page is updated in place while navigating.
document.addEventListener('change', ({ target }) => {
  if (!target.matches('input[type="checkbox"][id]')) return

  for (const field of document.querySelectorAll(`[data-on-with="${target.id}"]`)) field.disabled = !target.checked
  for (const field of document.querySelectorAll(`[data-off-with="${target.id}"]`)) field.disabled = target.checked
})
