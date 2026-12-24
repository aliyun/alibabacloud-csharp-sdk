// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ModelStudio20260210.Models
{
    public class GetTelemetrySettingsResponseBody : TeaModel {
        /// <summary>
        /// <para>The business error code. This parameter is usually empty or not returned when the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Telemetry.InvalidParams</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The array of observability configuration records that meet the conditions. An empty array is returned if no matching configuration is found. Records with a disabled status are not automatically appended.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<GetTelemetrySettingsResponseBodyData> Data { get; set; }
        public class GetTelemetrySettingsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The resource ID of the observability configuration. The current value is <c>all</c>, which indicates all models.</para>
            /// 
            /// <b>Example:</b>
            /// <para>all</para>
            /// </summary>
            [NameInMap("resourceId")]
            [Validation(Required=false)]
            public string ResourceId { get; set; }

            /// <summary>
            /// <para>The resource type of the observability configuration. The value is <c>model</c> for model scenarios.</para>
            /// 
            /// <b>Example:</b>
            /// <para>model</para>
            /// </summary>
            [NameInMap("resourceType")]
            [Validation(Required=false)]
            public string ResourceType { get; set; }

            /// <summary>
            /// <para>The status of the observability configuration. The value is in lowercase. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><c>enable</c>: enabled.</description></item>
            /// <item><description><c>disable</c>: disabled.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>enable</para>
            /// </summary>
            [NameInMap("telemetryStatus")]
            [Validation(Required=false)]
            public string TelemetryStatus { get; set; }

            /// <summary>
            /// <para>The type of the observability configuration. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><c>AuditLog</c>: model audit logs.</description></item>
            /// <item><description><c>InferenceLog</c>: model inference logs.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>AuditLog</para>
            /// </summary>
            [NameInMap("telemetryType")]
            [Validation(Required=false)]
            public string TelemetryType { get; set; }

            /// <summary>
            /// <para>The ID of the workspace to which the observability configuration belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ws-xxxxxxxxxxxxxxxx</para>
            /// </summary>
            [NameInMap("workspaceId")]
            [Validation(Required=false)]
            public string WorkspaceId { get; set; }

        }

        /// <summary>
        /// <para>The business error message. This parameter is usually empty or not returned when the request is successful. The language is determined by the locale parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Invalid request parameters</para>
        /// </summary>
        [NameInMap("errorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        /// <summary>
        /// <para>The request ID, which is used to locate and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A1F397-6D12-12CF-9575-FF4383C5EA11</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><c>true</c>: The request is successful.</description></item>
        /// <item><description><c>false</c>: The request fails.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
