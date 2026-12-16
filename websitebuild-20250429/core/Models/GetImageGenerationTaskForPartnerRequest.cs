// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class GetImageGenerationTaskForPartnerRequest : TeaModel {
        /// <summary>
        /// <para>Required. The task UUID returned by the submit operation. Only tasks created by the current trusted Alibaba Cloud account can be queried. Tasks from other accounts are treated as non-existent. The original site or metering parameters cannot be overridden.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>95495b96-6b2c-4ab6-a0a9-0f318d8c7dd7</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

    }

}
