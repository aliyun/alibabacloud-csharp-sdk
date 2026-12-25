// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Kvcachestore20260617.Models
{
    public class GetPoolResponseBody : TeaModel {
        /// <summary>
        /// <para>The pool details.</para>
        /// </summary>
        [NameInMap("Pool")]
        [Validation(Required=false)]
        public GetPoolResponseBodyPool Pool { get; set; }
        public class GetPoolResponseBodyPool : TeaModel {
            /// <summary>
            /// <para>The access endpoint, which is the user-side endpoint domain name. This parameter is returned only when the access link is Active.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ep-xxxxx.epsrv-xxxxx.cn-hangzhou.privatelink.aliyuncs.com</para>
            /// </summary>
            [NameInMap("AccessEndpoint")]
            [Validation(Required=false)]
            public string AccessEndpoint { get; set; }

            /// <summary>
            /// <para>The creation time in ISO 8601 format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-06-18T10:00:00Z</para>
            /// </summary>
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public string CreateTime { get; set; }

            /// <summary>
            /// <para>The pool description.</para>
            /// 
            /// <b>Example:</b>
            /// <para>production g3 pool</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The list of account UIDs in the endpoint service whitelist.</para>
            /// </summary>
            [NameInMap("EndpointServiceWhitelist")]
            [Validation(Required=false)]
            public List<string> EndpointServiceWhitelist { get; set; }

            /// <summary>
            /// <para>The pool name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>production-pool</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>Pool ID</para>
            /// 
            /// <b>Example:</b>
            /// <para>kvcs-pool-xxx</para>
            /// </summary>
            [NameInMap("PoolId")]
            [Validation(Required=false)]
            public string PoolId { get; set; }

            /// <summary>
            /// <para>The region ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The pool status. Valid values: Creating, Created, Stopping, Stopped, Resuming, and Deleting.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Created</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <para>The zone ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou-a</para>
            /// </summary>
            [NameInMap("ZoneId")]
            [Validation(Required=false)]
            public string ZoneId { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>request-id-xxx</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
