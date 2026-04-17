// FoundIT - Main JavaScript

function toggleMenu() {
    var menu = document.getElementById('mobileMenu');
    if (menu) menu.classList.toggle('open');
}


document.addEventListener('DOMContentLoaded', function () {
    // Theme handling removed

    // Auto-hide toasts
    var toasts = document.querySelectorAll('.alert-toast');
    toasts.forEach(function (toast) {
        setTimeout(function () {
            toast.style.transition = 'all 0.4s ease';
            toast.style.opacity = '0';
            toast.style.transform = 'translateX(120%)';
            setTimeout(function () { toast.remove(); }, 400);
        }, 4000);
    });

    // Animate stat numbers
    var statNumbers = document.querySelectorAll('.stat-number');
    if (statNumbers.length > 0) {
        var observer = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (entry.isIntersecting) {
                    animateNumber(entry.target);
                    observer.unobserve(entry.target);
                }
            });
        }, { threshold: 0.5 });
        statNumbers.forEach(function (el) { observer.observe(el); });
    }

    // Animate cards
    var cards = document.querySelectorAll('.item-card, .step-card');
    if (cards.length > 0 && 'IntersectionObserver' in window) {
        var cardObserver = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry, i) {
                if (entry.isIntersecting) {
                    setTimeout(function () {
                        entry.target.style.opacity = '1';
                        entry.target.style.transform = 'translateY(0)';
                    }, i * 60);
                    cardObserver.unobserve(entry.target);
                }
            });
        }, { threshold: 0.1 });
        cards.forEach(function (card) {
            card.style.opacity = '0';
            card.style.transform = 'translateY(20px)';
            card.style.transition = 'opacity 0.5s ease, transform 0.5s ease';
            cardObserver.observe(card);
        });
    }
});

function animateNumber(el) {
    var target = parseInt(el.textContent, 10);
    if (isNaN(target) || target === 0) return;
    var start = 0, duration = 800, startTime = null;
    function update(timestamp) {
        if (!startTime) startTime = timestamp;
        var progress = Math.min((timestamp - startTime) / duration, 1);
        var ease = 1 - Math.pow(1 - progress, 3);
        el.textContent = Math.floor(ease * target);
        if (progress < 1) requestAnimationFrame(update);
        else el.textContent = target;
    }
    requestAnimationFrame(update);
}

function copyLink() {
    navigator.clipboard.writeText(window.location.href).then(function () {
        var btn = document.activeElement;
        if (btn) {
            var original = btn.innerHTML;
            btn.innerHTML = '<i class="fas fa-check"></i> Копирано!';
            setTimeout(function () { btn.innerHTML = original; }, 2000);
        }
    });
}

function previewImage(input) {
    var preview = document.getElementById('imagePreview');
    var img = document.getElementById('previewImg');
    if (input.files && input.files[0]) {
        var reader = new FileReader();
        reader.onload = function (e) {
            img.src = e.target.result;
            preview.style.display = 'block';
        };
        reader.readAsDataURL(input.files[0]);
    }
}

document.addEventListener('click', function (e) {
    var menu = document.getElementById('mobileMenu');
    var toggle = document.querySelector('.nav-toggle');
    if (menu && toggle && !menu.contains(e.target) && !toggle.contains(e.target)) {
        menu.classList.remove('open');
    }
});
