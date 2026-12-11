const currency = new Intl.NumberFormat('en-SG', { style: 'currency', currency: 'SGD' })

export const money = (amount: number) => currency.format(amount)
