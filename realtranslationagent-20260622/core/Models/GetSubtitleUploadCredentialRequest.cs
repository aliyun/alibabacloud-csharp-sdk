// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RealTranslationAgent20260622.Models
{
    public class GetSubtitleUploadCredentialRequest : TeaModel {
        /// <summary>
        /// <para>The API key that serves as the identity of member accounts. You can obtain it from the Ruiyibao console.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sk-2***s</para>
        /// </summary>
        [NameInMap("APIKey")]
        [Validation(Required=false)]
        public string APIKey { get; set; }

        /// <summary>
        /// <para>The task ID.</para>
        /// <list type="bullet">
        /// <item><description>TaskId is returned after you submit a SubmitTranslationTask task.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>hNO356bunWkIigoz</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

    }

}
