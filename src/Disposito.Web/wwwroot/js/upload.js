// Tells what is about to be uploaded, and stops what the server would refuse before it is sent.
// Listens to the whole document, as the page is updated in place while navigating.
const inputSelector = 'input[type="file"][data-max-bytes]'

document.addEventListener('change', ({ target }) => {
  if (!target.matches(inputSelector)) return

  const files = [...target.files]
  const megabytes = files.reduce((total, file) => total + file.size, 0) / 1e6
  const maxMegabytes = Number(target.dataset.maxBytes) / 1e6
  const maxFiles = Number(target.dataset.maxFiles || Infinity)

  target.setCustomValidity(
    files.length > maxFiles ? `You only have ${maxFiles} ${maxFiles === 1 ? 'shot' : 'shots'} left.`
    : megabytes > maxMegabytes ? `Choose at most ${Math.floor(maxMegabytes)} MB at once.`
    : ''
  )

  const summary = target.form.querySelector('[data-upload-summary]')
  summary.textContent = files.length === 0
    ? summary.dataset.uploadSummary
    : `${files.length} selected · ${megabytes.toFixed(1)} MB`

  target.reportValidity()
})

// Uploads can take a while, during which a second click would send everything again.
document.addEventListener('submit', event => {
  const form = event.target
  if (!form.querySelector(inputSelector)) return

  if (form.ariaBusy === 'true') {
    event.preventDefault()
    return
  }

  form.ariaBusy = 'true'
  event.submitter.textContent = 'Uploading…'
})
