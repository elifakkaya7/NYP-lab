# NYP Lab – Akıllı Ev Simülatörü

Nesneye Yönelik Programlama lab görevleri. Her hafta ayrı bir dosyada geliştirilmiştir.

| Dosya | İçerik |
|---|---|
| `hafta1.cs` | Cihaz sınıfı, cihaz listeleme, ekleme, açma ve kapatma |
| `hafta2.cs` | Soyut `Cihaz` sınıfı, `Lamba`, `Klima`, `GuvenlikSistemi` sınıfları ve `IAyarlanabilir` arayüzü |
| `hafta3.cs` | `CihazYoneticisi`, `IBildirimServisi` ve `KonsolBildirimServisi` ile bildirim sistemi |

Çalıştırmak için:

```
dotnet run hafta3.cs
```

## Hafta 3 – Sorular

### CihazYoneticisi neden oluşturuldu?

Hafta 2'de `Program` sınıfı hem menüyü yönetiyor hem de cihaz listesini tutup cihaz bulma, açma, kapatma ve ayarlama işlemlerini yapıyordu. Bu, tek bir sınıfın birden fazla işten sorumlu olması demekti. `CihazYoneticisi` oluşturularak cihazlarla ilgili bütün işlemler (ekleme, bulma, listeleme, açma, kapatma, ayarlama) tek bir sınıfta toplandı. Böylece `Program` yalnızca menüyü ve kullanıcıdan veri almayı yönetiyor, cihaz işlemleri ise `CihazYoneticisi` tarafından yapılıyor.

### CihazYoneticisi neden doğrudan KonsolBildirimServisi'ne bağlı değildir?

`CihazYoneticisi` somut `KonsolBildirimServisi` sınıfını değil, `IBildirimServisi` arayüzünü kullanır. Bildirimin nasıl gönderildiği (konsol, SMS, e-posta vb.) `CihazYoneticisi`'nin işi değildir; onun sadece "bir bildirim gönderilmesi" gerektiğini bilmesi yeterlidir. Eğer doğrudan `KonsolBildirimServisi`'ne bağlı olsaydı, ileride SMS bildirimine geçmek için `CihazYoneticisi` sınıfının kodunu değiştirmek gerekirdi. Arayüz kullanıldığı için yeni bir `SmsBildirimServisi : IBildirimServisi` sınıfı yazmak yeterlidir, `CihazYoneticisi` hiç değişmez.

### Bildirim servisi neden constructor üzerinden verilmektedir?

`CihazYoneticisi` kullanacağı bildirim servisini kendi içinde `new KonsolBildirimServisi()` ile oluşturursa yine o sınıfa bağımlı hale gelir. Servis constructor üzerinden dışarıdan verildiğinde (Dependency Injection), hangi bildirim yönteminin kullanılacağına `CihazYoneticisi` değil, onu oluşturan kod (`Main`) karar verir:

```csharp
IBildirimServisi bildirimServisi = new KonsolBildirimServisi();
CihazYoneticisi yonetici = new CihazYoneticisi(bildirimServisi);
```

Bildirim yöntemini değiştirmek için sadece `Main` içindeki bu satırı değiştirmek yeterlidir. Ayrıca `CihazYoneticisi`'nin bir bildirim servisi olmadan oluşturulamayacağı da baştan garanti edilmiş olur.

### Kullanılan SOLID prensipleri nelerdir? Kullanım amaçları nedir?

- **S – Single Responsibility (Tek Sorumluluk):** Her sınıfın tek bir görevi vardır. `Program` menüyü, `CihazYoneticisi` cihaz işlemlerini, `KonsolBildirimServisi` bildirimleri ekrana yazmayı, `Lamba`, `Klima` ve `GuvenlikSistemi` ise yalnızca kendi durumlarını yönetir. Cihaz sınıfları bildirim göndermekle ilgilenmez. Amaç, bir değişikliğin sadece ilgili sınıfı etkilemesidir.
- **O – Open/Closed (Açık/Kapalı):** Sistem genişlemeye açık, değişikliğe kapalıdır. Yeni bir bildirim yöntemi (örneğin SMS) eklemek için `IBildirimServisi`'ni uygulayan yeni bir sınıf yazılır, `CihazYoneticisi` değiştirilmez. Aynı şekilde `Cihaz`'dan türeyen yeni bir cihaz türü eklenebilir. Amaç, çalışan kodu bozmadan yeni özellik ekleyebilmektir.
- **L – Liskov Substitution (Yerine Geçebilme):** `Lamba`, `Klima` ve `GuvenlikSistemi` nesneleri `Cihaz` beklenen her yerde (`List<Cihaz>`, `CihazEkle(Cihaz)`) sorunsuz kullanılabilir. Aynı şekilde `IBildirimServisi`'ni uygulayan her sınıf `KonsolBildirimServisi`'nin yerine geçebilir. Amaç, alt sınıfların üst sınıfın yerine programı bozmadan kullanılabilmesidir.
- **I – Interface Segregation (Arayüz Ayrımı):** Ayarlama özellikleri ayrı bir `IAyarlanabilir` arayüzünde tutulmuştur. Bu sayede ayarlanamayan `GuvenlikSistemi` kullanmadığı metotları uygulamak zorunda kalmaz. `IBildirimServisi` de yalnızca bildirim göndermeyle ilgili tek bir metot içerir. Amaç, sınıfları ihtiyaç duymadıkları metotlara bağımlı yapmamaktır.
- **D – Dependency Inversion (Bağımlılıkların Tersine Çevrilmesi):** Üst seviye sınıf olan `CihazYoneticisi`, alt seviye `KonsolBildirimServisi`'ne değil, `IBildirimServisi` soyutlamasına bağlıdır ve bu bağımlılık constructor üzerinden verilir. Amaç, sınıflar arasındaki bağımlılığı azaltmak ve parçaların kolayca değiştirilebilmesini sağlamaktır.
