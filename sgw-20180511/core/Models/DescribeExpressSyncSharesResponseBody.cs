// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class DescribeExpressSyncSharesResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code. A status code of 200 indicates that the request was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The description of the request result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>EA258616-36AD-4609-A0A6-2B17C28CBF88</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        [NameInMap("Shares")]
        [Validation(Required=false)]
        public DescribeExpressSyncSharesResponseBodyShares Shares { get; set; }
        public class DescribeExpressSyncSharesResponseBodyShares : TeaModel {
            [NameInMap("Share")]
            [Validation(Required=false)]
            public List<DescribeExpressSyncSharesResponseBodySharesShare> Share { get; set; }
            public class DescribeExpressSyncSharesResponseBodySharesShare : TeaModel {
                [NameInMap("ExpressSyncId")]
                [Validation(Required=false)]
                public string ExpressSyncId { get; set; }

                [NameInMap("ExpressSyncState")]
                [Validation(Required=false)]
                public string ExpressSyncState { get; set; }

                [NameInMap("GatewayId")]
                [Validation(Required=false)]
                public string GatewayId { get; set; }

                [NameInMap("GatewayName")]
                [Validation(Required=false)]
                public string GatewayName { get; set; }

                [NameInMap("GatewayRegion")]
                [Validation(Required=false)]
                public string GatewayRegion { get; set; }

                [NameInMap("MnsQueue")]
                [Validation(Required=false)]
                public string MnsQueue { get; set; }

                [NameInMap("ShareName")]
                [Validation(Required=false)]
                public string ShareName { get; set; }

                [NameInMap("StorageBundleId")]
                [Validation(Required=false)]
                public string StorageBundleId { get; set; }

                [NameInMap("SyncProgress")]
                [Validation(Required=false)]
                public int? SyncProgress { get; set; }

            }

        }

        /// <summary>
        /// <para>Indicates whether the request was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
