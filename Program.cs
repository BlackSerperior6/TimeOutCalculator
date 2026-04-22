//Длина кадра в битах
double FrameLenght = 1024;

//Скорость передачи Мбит/с
double PathSpeed = 10;

//Дистанция между станциями в Км
double Distance = 1500;

//Скорость распространения в километрах в секунду (сейчас - атмосфера)
double PropagationSpeed = 300000;

//Время передачи в милисекундах
double Tf = FrameLenght / (PathSpeed * 1000000) * 1000;

//Время распространения в милисекундах
double TProp = Distance / PropagationSpeed * 1000;

//Время обработки в милисекундах
double TProc = 0;

//Время ответа в милисекундах
double TAck = 0;

//Итоговое T1 в милисекундах
double Ttotal = Tf + 2 * TProp + TProc + TAck;

Console.WriteLine(Ttotal);