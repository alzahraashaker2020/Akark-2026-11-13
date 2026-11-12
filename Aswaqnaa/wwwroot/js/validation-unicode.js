(function ($) {
    "use strict";
    if (!$ || !$.validator || !$.validator.methods.regex) return;

    var original = $.validator.methods.regex;
    $.validator.addMethod("regex", function (value, element, pattern) {
        // Unobtrusive's default adapter omits the Unicode flag required by \p{L}/\p{N}.
        // Keep its existing behavior for all other server-provided expressions.
        if (typeof pattern !== "string" || !/\\[pP]\{/.test(pattern)) {
            return original.call(this, value, element, pattern);
        }
        if (this.optional(element)) return true;
        try {
            var match = new RegExp(pattern, "u").exec(value);
            return !!match && match.index === 0 && match[0].length === value.length;
        } catch (error) {
            return false;
        }
    });
}(window.jQuery));
