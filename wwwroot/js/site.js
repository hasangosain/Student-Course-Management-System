// Initialize AOS (Animate On Scroll)
document.addEventListener('DOMContentLoaded', function() {
    AOS.init({
        duration: 800,
        easing: 'ease-in-out',
        once: true,
        offset: 100
    });
});

// Custom Cursor Effect
let cursor = document.querySelector('.cursor');
let cursorFollower = document.querySelector('.cursor-follower');

if (cursor && cursorFollower) {
    document.addEventListener('mousemove', (e) => {
        cursor.style.left = e.clientX + 'px';
        cursor.style.top = e.clientY + 'px';
        
        setTimeout(() => {
            cursorFollower.style.left = e.clientX + 'px';
            cursorFollower.style.top = e.clientY + 'px';
        }, 100);
    });

    // Cursor hover effects
    document.querySelectorAll('a, button, .btn').forEach(el => {
        el.addEventListener('mouseenter', () => {
            cursor.style.transform = 'scale(1.5)';
            cursorFollower.style.transform = 'scale(1.5)';
        });
        el.addEventListener('mouseleave', () => {
            cursor.style.transform = 'scale(1)';
            cursorFollower.style.transform = 'scale(1)';
        });
    });
}

// Loading Screen
window.addEventListener('load', function() {
    const loadingScreen = document.getElementById('loading-screen');
    if (loadingScreen) {
        setTimeout(() => {
            loadingScreen.classList.add('hidden');
            setTimeout(() => {
                loadingScreen.style.display = 'none';
            }, 500);
        }, 1000);
    }
});

// GSAP Animations
if (typeof gsap !== 'undefined') {
    // Animate page elements on load
    gsap.from('.stat-card', {
        duration: 0.8,
        y: 50,
        opacity: 0,
        stagger: 0.1,
        ease: 'power2.out'
    });

    // Animate cards on scroll
    gsap.utils.toArray('.course-card').forEach(card => {
        gsap.from(card, {
            scrollTrigger: {
                trigger: card,
                start: 'top 80%',
                toggleActions: 'play none none none'
            },
            duration: 0.6,
            y: 30,
            opacity: 0,
            ease: 'power2.out'
        });
    });

    // Navbar animation
    gsap.from('.navbar', {
        duration: 0.5,
        y: -100,
        opacity: 0,
        ease: 'power2.out'
    });
}

// Form Validation Animation
document.querySelectorAll('.needs-validation').forEach(form => {
    form.addEventListener('submit', function(event) {
        if (!form.checkValidity()) {
            event.preventDefault();
            event.stopPropagation();
            
            // Animate invalid fields
            form.querySelectorAll(':invalid').forEach(field => {
                gsap.to(field, {
                    duration: 0.3,
                    x: [-10, 10, -10, 10, 0],
                    ease: 'power2.out'
                });
            });
        }
        form.classList.add('was-validated');
    });
});

// Auto-dismiss alerts
setTimeout(function() {
    const alerts = document.querySelectorAll('.alert');
    alerts.forEach(alert => {
        if (alert.classList.contains('alert-dismissible')) {
            const bsAlert = new bootstrap.Alert(alert);
            setTimeout(() => {
                bsAlert.close();
            }, 5000);
        }
    });
}, 1000);

// Smooth scroll for anchor links
document.querySelectorAll('a[href^="#"]').forEach(anchor => {
    anchor.addEventListener('click', function(e) {
        const href = this.getAttribute('href');
        if (href !== '#' && href.length > 1) {
            e.preventDefault();
            const target = document.querySelector(href);
            if (target) {
                target.scrollIntoView({
                    behavior: 'smooth',
                    block: 'start'
                });
            }
        }
    });
});

// Counter Animation (for dashboard statistics)
function animateCounter(element, target, duration = 2000) {
    let start = 0;
    const increment = target / (duration / 16);
    const timer = setInterval(() => {
        start += increment;
        if (start >= target) {
            element.textContent = target;
            clearInterval(timer);
        } else {
            element.textContent = Math.floor(start);
        }
    }, 16);
}

// Initialize counters when they come into view
if (typeof IntersectionObserver !== 'undefined') {
    const counterObserver = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                const counter = entry.target;
                const target = parseInt(counter.getAttribute('data-target'));
                if (target && !counter.classList.contains('counted')) {
                    counter.classList.add('counted');
                    animateCounter(counter, target);
                }
            }
        });
    }, { threshold: 0.5 });

    document.querySelectorAll('.counter').forEach(counter => {
        counterObserver.observe(counter);
    });
}

// Table row animations
document.querySelectorAll('.table-hover tbody tr').forEach((row, index) => {
    if (typeof gsap !== 'undefined') {
        gsap.from(row, {
            duration: 0.4,
            x: -20,
            opacity: 0,
            delay: index * 0.05,
            ease: 'power2.out'
        });
    }
});

// Modal animations
document.querySelectorAll('.modal').forEach(modal => {
    modal.addEventListener('show.bs.modal', function() {
        if (typeof gsap !== 'undefined') {
            gsap.from(modal.querySelector('.modal-dialog'), {
                duration: 0.3,
                scale: 0.8,
                opacity: 0,
                ease: 'back.out(1.7)'
            });
        }
    });
});

// Search input focus animation
document.querySelectorAll('input[type="search"], input[type="text"]').forEach(input => {
    input.addEventListener('focus', function() {
        if (typeof gsap !== 'undefined') {
            gsap.to(this, {
                duration: 0.3,
                scale: 1.02,
                ease: 'power2.out'
            });
        }
    });
    
    input.addEventListener('blur', function() {
        if (typeof gsap !== 'undefined') {
            gsap.to(this, {
                duration: 0.3,
                scale: 1,
                ease: 'power2.out'
            });
        }
    });
});

// Grade badge hover effects
document.querySelectorAll('.badge').forEach(badge => {
    badge.addEventListener('mouseenter', function() {
        if (typeof gsap !== 'undefined') {
            gsap.to(this, {
                duration: 0.2,
                scale: 1.1,
                ease: 'power2.out'
            });
        }
    });
    
    badge.addEventListener('mouseleave', function() {
        if (typeof gsap !== 'undefined') {
            gsap.to(this, {
                duration: 0.2,
                scale: 1,
                ease: 'power2.out'
            });
        }
    });
});

