// Shows the website in the theme that is chosen, and saves it in a cookie, for the server to send every page
// in that theme from the start.
// Listens to the whole document, as the page is updated in place while navigating.
const { documentElement: root } = document

const show = theme => {
  if (theme === 'system') delete root.dataset.bsTheme
  else root.dataset.bsTheme = theme

  for (const item of document.querySelectorAll('[data-theme]')) {
    const isChosen = item.dataset.theme === theme

    item.classList.toggle('selected', isChosen)
    item.ariaCurrent = isChosen ? 'true' : null
    if (isChosen) document.querySelector('[data-theme-switch] > .bi').className = item.querySelector('.bi').className
  }
}

const choose = theme => {
  // Read by Theme.cs, which also makes it last.
  document.cookie = `disposito-theme=${theme}; path=/; max-age=${theme === 'system' ? 0 : 31536000}; samesite=lax`
  show(theme)
}

const isDark = () => root.dataset.bsTheme
  ? root.dataset.bsTheme === 'dark'
  : matchMedia('(prefers-color-scheme: dark)').matches

document.addEventListener('click', ({ target }) => {
  const item = target.closest('[data-theme]')

  if (item) {
    choose(item.dataset.theme)
    // Closing the menu hides the item, which would lose the focus.
    item.closest('.theme-toggle').querySelector('[data-bs-toggle]').focus()
  }

  if (target.closest('[data-theme-switch]')) choose(isDark() ? 'light' : 'dark')
})

// Going back to a page can show it as it was left, before another theme was chosen.
window.addEventListener('pageshow', () =>
  show(document.cookie.match(/disposito-theme=(dark|light)/)?.[1] ?? 'system')
)
