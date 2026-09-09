"use strict";
window.myTSLibrary = {
    calculateTotal: (a, b) => {
        try {
            console.log("Beregner i TS...");
            alert(a + '+ ' + b);
            return a + b;
        }
        catch (err) {
            alert(err);
            return -1;
        }
    }
};
//# sourceMappingURL=app.js.map