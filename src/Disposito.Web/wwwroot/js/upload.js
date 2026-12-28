// Tells what is about to be uploaded, and stops what the server would refuse before it is sent.
// Listens to the whole document, as the page is updated in place while navigating.
const inputSelector = 'input[type="file"][data-max-bytes]'

document.addEventListener('change', ({ target }) => {
  if (!target.matches(inputSelector)) return

  const files = [...target.files]
  const megabytes = files.reduce((total, file) => total + file.size, 0) / 1e6
  const maxMegabytes = Number(target.dataset.maxBytes) / 1e6
  const maxFiles = Number(target.dataset.maxFiles || Infinity)
  const megabytesLeft = Number(target.dataset.bytesLeft || Infinity) / 1e6

  target.setCustomValidity(
    files.length > maxFiles ? `You only have ${maxFiles} ${maxFiles === 1 ? 'shot' : 'shots'} left.`
    : megabytes > megabytesLeft && megabytesLeft < maxMegabytes ? `You only have ${Math.floor(megabytesLeft * 10) / 10} MB left.`
    : megabytes > maxMegabytes ? `Choose at most ${Math.floor(maxMegabytes)} MB at once.`
    : ''
  )

  const summary = target.form.querySelector('[data-upload-summary]')
  summary.textContent = files.length === 0
    ? summary.dataset.uploadSummary
    : `${files.length} selected · ${megabytes.toFixed(1)} MB`

  target.reportValidity()
})
