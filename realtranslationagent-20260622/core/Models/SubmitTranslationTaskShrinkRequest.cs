// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RealTranslationAgent20260622.Models
{
    public class SubmitTranslationTaskShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The API key that represents the identity of member accounts. You can obtain the API key from the Machine Translation console.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sk-0123456789ab****0123456789abcdef</para>
        /// </summary>
        [NameInMap("APIKey")]
        [Validation(Required=false)]
        public string APIKey { get; set; }

        /// <summary>
        /// <para>The ID of a previously submitted translation task. Pass this parameter when you resubmit a translation task.</para>
        /// <list type="bullet">
        /// <item><description>You must specify either this parameter or TaskId.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>f9c35b0453b</para>
        /// </summary>
        [NameInMap("BaseTaskId")]
        [Validation(Required=false)]
        public string BaseTaskId { get; set; }

        /// <summary>
        /// <para>The translation configuration.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///         &quot;SourceLanguage&quot;: &quot;zh&quot;,
        ///         &quot;TargetLanguage&quot;: &quot;en&quot;,
        ///         &quot;Style&quot;: &quot;minimal&quot;,
        ///         &quot;Font&quot;: &quot;Arial&quot;
        ///     }</para>
        /// </summary>
        [NameInMap("Config")]
        [Validation(Required=false)]
        public string ConfigShrink { get; set; }

        /// <summary>
        /// <para>The custom terms.</para>
        /// <remarks>
        /// <para>Notice: Custom terms are for reference only. The actual translation results may vary. The final output shall prevail.</notice></para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;SourceTerm&quot;:&quot;dog&quot;, &quot;TargetTerm&quot;:&quot;dog&quot;}]</para>
        /// </summary>
        [NameInMap("CustomTerms")]
        [Validation(Required=false)]
        public string CustomTermsShrink { get; set; }

        /// <summary>
        /// <para>The translation task ID.</para>
        /// <list type="bullet">
        /// <item><description>The task ID obtained from the UploadTranslationFile operation.</description></item>
        /// <item><description>You must specify either this parameter or BaseTaskId.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>f9c35b0453b</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        /// <summary>
        /// <para>Specifies whether to use the new commercial billing. If you set this parameter to true, members without bound seats are allowed to submit translations, and billing occurs when the download link for the translated text is obtained for the first time. If you set this parameter to false or do not pass this parameter, the legacy billing method is used.</para>
        /// </summary>
        [NameInMap("UseNewCommercialFlow")]
        [Validation(Required=false)]
        public bool? UseNewCommercialFlow { get; set; }

    }

}
