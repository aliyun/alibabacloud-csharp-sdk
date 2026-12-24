// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ModelStudio20260210.Models
{
    public class InitTelemetryStoreInstanceResponseBody : TeaModel {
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
        /// <para>The underlying Simple Log Service and observability storage instance status.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public InitTelemetryStoreInstanceResponseBodyData Data { get; set; }
        public class InitTelemetryStoreInstanceResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The storage instance information. This parameter can be empty when the instance is not ready.</para>
            /// </summary>
            [NameInMap("instanceInfo")]
            [Validation(Required=false)]
            public InitTelemetryStoreInstanceResponseBodyDataInstanceInfo InstanceInfo { get; set; }
            public class InitTelemetryStoreInstanceResponseBodyDataInstanceInfo : TeaModel {
                /// <summary>
                /// <para>The storage instance ID. In Simple Log Service scenarios, the format is <c>project/logstore</c>.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example-project/bailian-model-audit-log</para>
                /// </summary>
                [NameInMap("instanceId")]
                [Validation(Required=false)]
                public string InstanceId { get; set; }

            }

            /// <summary>
            /// <para>The storage instance status. Valid values: <c>NotExist</c> (no instance is found), <c>NotReady</c> (the instance is in initialization or is temporarily unqueryable), and <c>Ready</c> (the instance is ready). This parameter may be empty when the underlying service is not activated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Ready</para>
            /// </summary>
            [NameInMap("instanceStatus")]
            [Validation(Required=false)]
            public string InstanceStatus { get; set; }

            /// <summary>
            /// <para>Indicates whether Simple Log Service is activated. If the value is <c>false</c>, activate Simple Log Service first. This status does not indicate that the log delivery switch for the workspace is enabled.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("serviceOpenStatus")]
            [Validation(Required=false)]
            public bool? ServiceOpenStatus { get; set; }

        }

        /// <summary>
        /// <para>The business error message. This parameter is usually empty or not returned when the request is successful. The specific language is affected by <c>locale</c>.</para>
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
        /// <para>Indicates whether the request is processed successfully. <c>true</c> indicates success. <c>false</c> indicates failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
