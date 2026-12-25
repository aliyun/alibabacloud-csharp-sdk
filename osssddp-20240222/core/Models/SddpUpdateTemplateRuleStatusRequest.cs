// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.OssSddp20240222.Models
{
    public class SddpUpdateTemplateRuleStatusRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the recognition model. You can obtain the ID by calling SddpGetTemplate.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2601</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The language of the localizable text in the response. Common values are zh_cn (Simplified Chinese) and en_us (English).</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh_cn</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The AI recognition switch. A value of <c>1</c> indicates that AI recognition is enabled for the model, and a value of <c>0</c> indicates that AI recognition is disabled. The model switch is managed separately by Status. If you only want to modify the model switch, you can omit this parameter to retain the existing setting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("LlmStatus")]
        [Validation(Required=false)]
        public int? LlmStatus { get; set; }

        /// <summary>
        /// <para>The model switch. A value of <c>1</c> indicates that the model is enabled for recognition, and a value of <c>0</c> indicates that the model is disabled. This parameter can be used to adjust the data categories covered by the fixed recognition template for OSS. If you only want to modify the AI recognition switch, you can omit this parameter to retain the existing setting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public int? Status { get; set; }

    }

}
