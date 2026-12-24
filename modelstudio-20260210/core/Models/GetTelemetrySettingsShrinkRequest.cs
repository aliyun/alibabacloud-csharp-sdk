// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ModelStudio20260210.Models
{
    public class GetTelemetrySettingsShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The language used for returning business error messages. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><c>zh-CN</c>: Chinese.</description></item>
        /// <item><description><c>en-US</c>: English.
        /// Default value: <c>en-US</c>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh-CN</para>
        /// </summary>
        [NameInMap("locale")]
        [Validation(Required=false)]
        public string Locale { get; set; }

        /// <summary>
        /// <para>The array of resource IDs to query. Currently, only the JSON array <c>[&quot;all&quot;]</c> is supported. The array length is fixed to 1, which indicates all models. Pass the value as an array without wrapping it in extra JSON string quotes.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;all&quot;]</para>
        /// </summary>
        [NameInMap("resourceIds")]
        [Validation(Required=false)]
        public string ResourceIdsShrink { get; set; }

        /// <summary>
        /// <para>The resource type. Currently, only <c>model</c> is supported, which indicates a model.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>model</para>
        /// </summary>
        [NameInMap("resourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

        /// <summary>
        /// <para>The observability type to query. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><c>AuditLog</c>: model audit logs.</description></item>
        /// <item><description><c>InferenceLog</c>: model inference logs.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AuditLog</para>
        /// </summary>
        [NameInMap("telemetryType")]
        [Validation(Required=false)]
        public string TelemetryType { get; set; }

        /// <summary>
        /// <para>The workspace ID used for authentication and determining the query scope. A sub-workspace queries only its own configurations. A main workspace may query configurations of multiple workspaces under the account. Refer to the workspaceId in the returned records.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ws-xxxxxxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("workspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}
