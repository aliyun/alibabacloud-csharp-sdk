// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class ReportGenerationTargetRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the business instance to which the generation task belongs. Required. The value must be 1 to 96 characters in length and can contain letters, digits, periods, underscores, colons, and hyphens.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WS20261206090000000001</para>
        /// </summary>
        [NameInMap("BizId")]
        [Validation(Required=false)]
        public string BizId { get; set; }

        /// <summary>
        /// <para>The event ID. Used only for event association and can change across retries of the same task. Required. The value must be 1 to 96 characters in length and can contain letters, digits, periods, underscores, colons, and hyphens.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>event-20261206-001</para>
        /// </summary>
        [NameInMap("EventId")]
        [Validation(Required=false)]
        public string EventId { get; set; }

        /// <summary>
        /// <para>The target of the generation task. Required. Valid values: WXZ_1_0 and YUNQI_NATIVE.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>YUNQI_NATIVE</para>
        /// </summary>
        [NameInMap("GenerationTarget")]
        [Validation(Required=false)]
        public string GenerationTarget { get; set; }

        /// <summary>
        /// <para>The ID of the partner application bound to the business instance in the current environment. Required. The value must be 1 to 96 characters in length and can contain letters, digits, periods, underscores, colons, and hyphens.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>app-example-001</para>
        /// </summary>
        [NameInMap("ProviderAppId")]
        [Validation(Required=false)]
        public string ProviderAppId { get; set; }

        /// <summary>
        /// <para>The generation task ID in the partner application. Must remain consistent across retries. Required. The value must be 1 to 96 characters in length and can contain letters, digits, periods, underscores, colons, and hyphens.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>generation-task-001</para>
        /// </summary>
        [NameInMap("ProviderTaskId")]
        [Validation(Required=false)]
        public string ProviderTaskId { get; set; }

    }

}
