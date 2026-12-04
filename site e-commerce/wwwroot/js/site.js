// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

document.querySelectorAll('[data-submit-on-change]').forEach((filter) => {
    filter.addEventListener('change', () => filter.form?.requestSubmit());
});
