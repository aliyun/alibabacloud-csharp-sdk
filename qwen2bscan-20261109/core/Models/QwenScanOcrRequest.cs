// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Qwen2BScan20261109.Models
{
    public class QwenScanOcrRequest : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAusB9Y9Z4xkAAAAASUVORK5CYII=</para>
        /// </summary>
        [NameInMap("dataBase64")]
        [Validation(Required=false)]
        public string DataBase64 { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>image</para>
        /// </summary>
        [NameInMap("dataType")]
        [Validation(Required=false)]
        public string DataType { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para><a href="https://example.com/images/sample.png">https://example.com/images/sample.png</a></para>
        /// </summary>
        [NameInMap("dataUrl")]
        [Validation(Required=false)]
        public string DataUrl { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>{&quot;function_option&quot;:&quot;RecognizeGeneralDocument&quot;}</para>
        /// </summary>
        [NameInMap("inputConfigs")]
        [Validation(Required=false)]
        public string InputConfigs { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>ocr</para>
        /// </summary>
        [NameInMap("serviceOption")]
        [Validation(Required=false)]
        public string ServiceOption { get; set; }

    }

}
