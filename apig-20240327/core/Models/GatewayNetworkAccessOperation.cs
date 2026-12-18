// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class GatewayNetworkAccessOperation : TeaModel {
        /// <summary>
        /// <para>The currently effective mode, distinguished from the target mode being implemented.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Internet</para>
        /// </summary>
        [NameInMap("effectiveNetworkAccessType")]
        [Validation(Required=false)]
        public string EffectiveNetworkAccessType { get; set; }

        /// <summary>
        /// <para>The private network security group ID fixed for this operation. The original value must be used for recovery operations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sg-bp1abc1234567890****</para>
        /// </summary>
        [NameInMap("endpointSecurityGroupId")]
        [Validation(Required=false)]
        public string EndpointSecurityGroupId { get; set; }

        /// <summary>
        /// <para>The error code of the most recent operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NetworkAccessNotConverged</para>
        /// </summary>
        [NameInMap("lastErrorCode")]
        [Validation(Required=false)]
        public string LastErrorCode { get; set; }

        /// <summary>
        /// <para>The error details of the most recent operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The network endpoint switchover is not complete. Check the dependencies and retry the original operation</para>
        /// </summary>
        [NameInMap("lastErrorMessage")]
        [Validation(Required=false)]
        public string LastErrorMessage { get; set; }

        /// <summary>
        /// <para>The most recent observation time in RFC3339 format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-17T07:15:30.123Z</para>
        /// </summary>
        [NameInMap("observedAt")]
        [Validation(Required=false)]
        public string ObservedAt { get; set; }

        /// <summary>
        /// <para>The ID of the network change operation. Explicit retries must include the original ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>b6324124-9abd-4166-845a-332e7730a141</para>
        /// </summary>
        [NameInMap("operationId")]
        [Validation(Required=false)]
        public string OperationId { get; set; }

        /// <summary>
        /// <para>Indicates whether uncleared endpoint resources remain, which may continue to incur charges.</para>
        /// </summary>
        [NameInMap("resourceMayBeCharged")]
        [Validation(Required=false)]
        public bool? ResourceMayBeCharged { get; set; }

        /// <summary>
        /// <para>Specifies whether a retry with the original operation ID and parameters is allowed after a failure.</para>
        /// </summary>
        [NameInMap("retryable")]
        [Validation(Required=false)]
        public bool? Retryable { get; set; }

        /// <summary>
        /// <para>The effective mode at the start of the operation: Internet, Intranet, or InternetAndIntranet.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Internet</para>
        /// </summary>
        [NameInMap("sourceNetworkAccessType")]
        [Validation(Required=false)]
        public string SourceNetworkAccessType { get; set; }

        /// <summary>
        /// <para>The most recently persisted execution stage.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Pending</para>
        /// </summary>
        [NameInMap("stage")]
        [Validation(Required=false)]
        public string Stage { get; set; }

        /// <summary>
        /// <para>The operation status: Processing, Failed, or Succeeded. Only Succeeded indicates that the change is complete.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Failed</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The target mode for this operation: Internet, Intranet, or InternetAndIntranet.</para>
        /// 
        /// <b>Example:</b>
        /// <para>InternetAndIntranet</para>
        /// </summary>
        [NameInMap("targetNetworkAccessType")]
        [Validation(Required=false)]
        public string TargetNetworkAccessType { get; set; }

    }

}
