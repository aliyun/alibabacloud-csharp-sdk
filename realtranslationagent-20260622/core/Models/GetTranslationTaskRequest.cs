// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.RealTranslationAgent20260622.Models
{
    public class GetTranslationTaskRequest : TeaModel {
        /// <summary>
        /// <para>The API key that represents the identity of member accounts. You can obtain the API key from the Ruiyibao console.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sk-0123456789ab****0123456789abcdef</para>
        /// </summary>
        [NameInMap("APIKey")]
        [Validation(Required=false)]
        public string APIKey { get; set; }

        /// <summary>
        /// <para>The ID of the translation task. This ID is returned by the UploadTranslationFile operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>f9c35b0453b</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

    }

}
