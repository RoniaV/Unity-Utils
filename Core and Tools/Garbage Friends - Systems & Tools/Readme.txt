Quiero crear una carpeta con los sistemas mas interesantes de Garbage Friends. Estos creo que son la tool para crear la Database (este ya esta), el sistema de colocacion de muebles y el sistema de guardado de datos.

Me gustaria adaptar el codigo de estos sistemas a mi forma de programar ahora. Creo que la programacion no esta mal hecha, pero hay muchas convenciones de formato que ahora aplico que antes no. Ademas habria que separar dividir por responsabilidad mucho mas los scripts, hay algunos que ocupan muchas lineas, aunan muchas responsabilidades e incluso tienen mas de una clase por script. Por ultimo, me gustaria hacerle una pasada de comprobacion de bugs, vulnerabilidades y mejoras para la reutilizacion, asi como revisar la nomenclatura (de todo: clases, metodos, variables, etc).

Tambien quiero que todo el codigo este comentado (al estilo de como lo hemos hecho hasta ahora), que el repositorio tenga su Readme completo y que cada carpeta tenga su propio Readme explicando un poco mas en detalle el sistema que contiene (al estilo de como lo hiciste en Unity Utils).

Si te hace falta algo mas de codigo que este referenciado en los scripts que te he pasado (la carpeta de GridPlacementSystem), dimelo y te lo envio.

Quiero que estos sistemas esten divididos en estas carpetas:

- Furniture Database Tool: quizas aqui se podria incluir el ObjectsDatabaseSO, por hacerla mas completa y entendible. O al menos mencionarlo o poner un enlace al codigo. Lo dejo en tus manos el criterio de si esta carpeta deberia completarse con algo mas.

- Furniture Save System: para esto hay que refactorizar el codigo y separar la logica de guardado del resto de la logica del juego.
Quiero que aqui se pueda ver de forma aislada el sistema que me invente para poder guardar los datos con las limitaciones de los PlayerPrefs que trae por defecto Unity.
En principio lo hice asi por dos razones: 1, es la manera en la que siempre he estado acostumbrado a trabajar para guardar la partida de los jugadores; y 2, asi podia guardar la partida en la build de WebGL de forma local (sin que los jugadores tuviesen que descargarse ningun archivo ni hacer nada extraño) y que fuese completamente jugable desde itch.io.

- Furniture System: quiero que aqui se vea como gestionaba toda la logica de la colocacion, eliminacion y demas de los muebles. Creo que es un sistema lo suficientemente complejo y chulo para poder enseñar.
Si quieres puedes mencionar que al principio utilice el sistema de colocacion de muebles de SunnyValleyStudio (https://github.com/SunnyValleyStudio/Grid-Placement-System-Unity-2022), aunque despues es verdad que lo cambie muchisimo para adaptarlo a mi juego, al final fue mas un soporte para la arquitectura que un uso del codigo literal.
Es cierto, que tal y como esta el codigo ahora mismo, se quedo a medias de una actualizacion donde podias colocar muebles encima (o "dentro", anidados, como quieras llamarlo) de otros muebles, pero nunca llegue a terminarlo y es posible que el codigo de errores o tenga partes incompletas.
Tambien tengo que decir que no se hasta que punto quizas seria interesante dividir este sistema en dos partes: 1, la parte de los datos del grid/placement/etc, ya que en si mismo es bastante complejo e interesante de ver por su cuenta; y 2, la parte de la logica, que maneja los cambios de "estado", las acciones que se pueden hacer y como y cuando debe ocurrir cada cosa.