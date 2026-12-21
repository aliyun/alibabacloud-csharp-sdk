// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class UpdateManagedCollectorResponseBody : TeaModel {
        /// <summary>
        /// <para>The managed Collector instance identity. This value is returned by the create operation. Use the same instance identity for query, update, and delete operations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mc-0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("collectorId")]
        [Validation(Required=false)]
        public string CollectorId { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request, which is used to locate server-side requests and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>473469C7-AA6F-4DC5-B3DB-A3DC0DE3C83E</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The instance revision number, which indicates the instance change revision accepted by the control plane. When updating, pass the current value obtained from the query to expectedVersion.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("revision")]
        [Validation(Required=false)]
        public long? Revision { get; set; }

        /// <summary>
        /// <para>The instance status. Valid values: Creating, Running, Updating, Failed, Deleting, and Deleted. The status after an operation is accepted does not indicate that the asynchronous deployment or cleanup is complete.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Updating</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The control plane dry run results. This is returned only for dry run requests and does not start the Collector.</para>
        /// </summary>
        [NameInMap("validation")]
        [Validation(Required=false)]
        public UpdateManagedCollectorResponseBodyValidation Validation { get; set; }
        public class UpdateManagedCollectorResponseBodyValidation : TeaModel {
            /// <summary>
            /// <para>Specifies whether the current change involves listener adjustments for the private network receiving protocols. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Required.</description></item>
            /// <item><description>false: Not required.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("listenersChange")]
            [Validation(Required=false)]
            public bool? ListenersChange { get; set; }

            /// <summary>
            /// <para>Specifies whether the current change involves workload replacement. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Required.</description></item>
            /// <item><description>false: Not required.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("podReplacement")]
            [Validation(Required=false)]
            public bool? PodReplacement { get; set; }

            /// <summary>
            /// <para>Specifies whether the current control plane dry run is passed. A value of true indicates that the validation is passed. The dry run does not start the Collector and does not replace the configuration compatibility verification after the target open-source version is running.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("valid")]
            [Validation(Required=false)]
            public bool? Valid { get; set; }

        }

    }

}
