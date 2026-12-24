const menuButton = document.querySelector('.menu-toggle');
const navigation = document.querySelector('#primary-nav');

menuButton.addEventListener('click', () => {
  const isOpen = menuButton.getAttribute('aria-expanded') === 'true';
  menuButton.setAttribute('aria-expanded', String(!isOpen));
  menuButton.querySelector('.visually-hidden').textContent = isOpen ? 'Open menu' : 'Close menu';
  navigation.classList.toggle('is-open', !isOpen);
});

navigation.querySelectorAll('a').forEach((link) => {
  link.addEventListener('click', () => {
    menuButton.setAttribute('aria-expanded', 'false');
    menuButton.querySelector('.visually-hidden').textContent = 'Open menu';
    navigation.classList.remove('is-open');
  });
});

const contactForm = document.querySelector('#contact-form');
const formResult = document.querySelector('#form-result');

contactForm.addEventListener('submit', (event) => {
  event.preventDefault();

  if (!contactForm.reportValidity()) return;

  const formData = new FormData(contactForm);
  const name = String(formData.get('name')).trim();
  const property = String(formData.get('property')).toLowerCase();
  formResult.textContent = `Thanks, ${name}. Your ${property} request is ready to review. This demo does not send or store it.`;
  contactForm.reset();
});

document.querySelector('#year').textContent = new Date().getFullYear();
