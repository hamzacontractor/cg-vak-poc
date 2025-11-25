// Index.js - Home page specific JavaScript for Echo Service

$(document).ready(function () {
  const textInput = $("#textInput");
  const submitBtn = $("#submitBtn");
  const clearBtn = $("#clearBtn");
  const responseSection = $("#responseSection");
  const responseContent = $("#responseContent");
  const charCount = $("#currentCount");
  const btnText = $("#btnText");
  const btnSpinner = $("#btnSpinner");

  // Get API base URL from configuration (passed via data attribute)
  const apiBaseUrl = $("#echoForm").data("api-url");

  // Character counter
  textInput.on("input", function () {
    const length = $(this).val().length;
    charCount.text(length);
  });

  // Show success response
  function showSuccess(echoedText, timestamp) {
    const formattedTime = new Date(timestamp).toLocaleString("en-US", {
      year: "numeric",
      month: "short",
      day: "numeric",
      hour: "2-digit",
      minute: "2-digit",
      second: "2-digit",
    });

    responseContent.html(`
            <div class="alert alert-success shadow-sm animate__animated animate__fadeInUp" role="alert">
                <div class="d-flex align-items-start">
                    <div class="flex-shrink-0">
                        <i class="bi bi-check-circle-fill fs-2 text-success"></i>
                    </div>
                    <div class="flex-grow-1 ms-3">
                        <h5 class="alert-heading fw-bold mb-2">Success!</h5>
                        <hr>
                        <div class="mb-3">
                            <label class="fw-bold text-muted small d-block mb-1">ECHOED MESSAGE:</label>
                            <p class="fs-5 mb-0 text-dark">"${escapeHtml(
                              echoedText
                            )}"</p>
                        </div>
                        <div class="d-flex align-items-center text-muted small">
                            <i class="bi bi-clock me-2"></i>
                            <span>Received at ${formattedTime}</span>
                        </div>
                    </div>
                </div>
            </div>
        `);

    responseSection.removeClass("d-none").hide().slideDown(400);

    // Scroll to response
    $("html, body").animate(
      {
        scrollTop: responseSection.offset().top - 100,
      },
      500
    );
  }

  // Show error response
  function showApiError(errorMessage) {
    responseContent.html(`
            <div class="alert alert-danger shadow-sm animate__animated animate__fadeInUp" role="alert">
                <div class="d-flex align-items-start">
                    <div class="flex-shrink-0">
                        <i class="bi bi-exclamation-triangle-fill fs-2 text-danger"></i>
                    </div>
                    <div class="flex-grow-1 ms-3">
                        <h5 class="alert-heading fw-bold mb-2">Error</h5>
                        <hr>
                        <p class="mb-0">${escapeHtml(errorMessage)}</p>
                    </div>
                </div>
            </div>
        `);

    responseSection.removeClass("d-none").hide().slideDown(400);
  }

  // Escape HTML to prevent XSS
  function escapeHtml(text) {
    const map = {
      "&": "&amp;",
      "<": "&lt;",
      ">": "&gt;",
      '"': "&quot;",
      "'": "&#039;",
    };
    return text.replace(/[&<>"']/g, (m) => map[m]);
  }

  // Set loading state
  function setLoading(isLoading) {
    if (isLoading) {
      submitBtn.prop("disabled", true);
      textInput.prop("disabled", true);
      clearBtn.prop("disabled", true);
      btnText.text("Sending...");
      btnSpinner.removeClass("d-none");
    } else {
      submitBtn.prop("disabled", false);
      textInput.prop("disabled", false);
      clearBtn.prop("disabled", false);
      btnText.text("Send Message");
      btnSpinner.addClass("d-none");
    }
  }

  // Form submission
  $("#echoForm").on("submit", function (e) {
    e.preventDefault();

    // Check if form is valid (jQuery Unobtrusive Validation)
    if (!$(this).valid()) {
      return;
    }

    const inputText = textInput.val();

    // Set loading state
    setLoading(true);

    // Call API
    $.ajax({
      url: `${apiBaseUrl}/api/text/echo`,
      type: "POST",
      contentType: "application/json",
      data: JSON.stringify({ text: inputText }),
      success: function (response) {
        setLoading(false);
        showSuccess(response.echoedText, response.timestamp);
      },
      error: function (xhr) {
        setLoading(false);

        let errorMessage = "An error occurred while processing your request.";

        if (xhr.status === 400 && xhr.responseJSON) {
          // Handle validation errors
          if (xhr.responseJSON.errors) {
            const errors = [];
            $.each(xhr.responseJSON.errors, function (key, value) {
              if (Array.isArray(value)) {
                errors.push(...value);
              } else {
                errors.push(value);
              }
            });
            errorMessage = errors.join(" ");
          } else if (xhr.responseJSON.message) {
            errorMessage = xhr.responseJSON.message;
          }
        } else if (xhr.status === 0) {
          errorMessage = `Unable to connect to the server. Please ensure the API is running on ${apiBaseUrl}`;
        } else if (xhr.status === 500) {
          errorMessage = "Server error occurred. Please try again later.";
        }

        showApiError(errorMessage);
      },
    });
  });

  // Clear button
  clearBtn.on("click", function () {
    textInput.val("").trigger("input");
    $("#echoForm").validate().resetForm();
    responseSection.slideUp(300, function () {
      $(this).addClass("d-none");
      responseContent.html("");
    });
    textInput.focus();
  });

  // Auto-focus on load
  textInput.focus();
});
