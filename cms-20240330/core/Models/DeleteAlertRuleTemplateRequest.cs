// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class DeleteAlertRuleTemplateRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to force delete the custom alert rule template. If this parameter is set to <c>false</c>, the deletion is blocked if alert rule application records exist. If this parameter is set to <c>true</c>, this restriction is bypassed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("forceDelete")]
        [Validation(Required=false)]
        public string ForceDelete { get; set; }

        /// <summary>
        /// <para>The primary key ID of the custom alert rule template to be deleted. The value must be a positive integer.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345</para>
        /// </summary>
        [NameInMap("id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The business source (monitoring type). Valid values:</para>
        /// <list type="bullet">
        /// <item><description>CI: CloudInsight.</description></item>
        /// <item><description>CMS_ENT: Hybrid Cloud Monitoring.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CI</para>
        /// </summary>
        [NameInMap("lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The template UUID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>template-12345678-1234-4abc-8def-123456789abc</para>
        /// </summary>
        [NameInMap("uuid")]
        [Validation(Required=false)]
        public string Uuid { get; set; }

    }

}
