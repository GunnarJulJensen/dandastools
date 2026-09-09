(window as any).myTSLibrary = {
    calculateTotal: (a: number, b: number): number => {
        try {
            console.log("Beregner i TS...")
            alert(a + '+ ' + b)
            return a + b
        }
        catch (err) {
            alert(err)
            return -1
        }
    }
};