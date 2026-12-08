Hafta-3 Proje Soruları:


Soru 1. CihazYoneticisi neden oluşturuldu?

Cevap: Cihaz Yönetimini tek bir noktada toplayabilmek için.

Soru 2. CihazYoneticisi neden doğrudan KonsolBildirimServisine bağlı değildir?

Cevap: Bu durum Dependency Inversion Principle (DIP) ilkesine karşıt bir yaklaşım olurdu,
    classlar birbirine doğrudan bağımlı olmak yerine onların interfacelerine bağımlı olmalıdır.

Soru 3. Bildirim servisi neden constructor üzerinden verilmektedir?

Cevap: Obje ilk oluşturulduğunda verilip daha sonra dokunulmasının engellenmesi için.
