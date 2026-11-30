// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class TranspositionResult : TeaModel {
        /// <summary>
        /// <list type="bullet">
        /// <item><description>The target language for translation transposition. For more information, see the list of target languages for video translation.</description></item>
        /// <item><description>This field is only used in video translation scenarios.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("TargetLanguage")]
        [Validation(Required=false)]
        public string TargetLanguage { get; set; }

        /// <summary>
        /// <list type="bullet">
        /// <item><description>The text after translation transposition, which is the expected output text after the matched hot word is translated. The maximum length is 100 characters.</description></item>
        /// <item><description>This field is only used in scenarios related to the translation feature.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>hello</para>
        /// </summary>
        [NameInMap("TranslatedText")]
        [Validation(Required=false)]
        public string TranslatedText { get; set; }

    }

}
