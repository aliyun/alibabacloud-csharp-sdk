// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Appstream_center20210901.Models
{
    public class CreateWuyingServerResponseBody : TeaModel {
        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public CreateWuyingServerResponseBodyData Data { get; set; }
        public class CreateWuyingServerResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The order ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>23429322113****</para>
            /// </summary>
            [NameInMap("OrderId")]
            [Validation(Required=false)]
            public string OrderId { get; set; }

            /// <summary>
            /// <para>The list of WUYING server IDs.</para>
            /// <para><b>When AutoPay is set to false and the order is unpaid, these IDs are pre-allocated for the order. The actual WUYING servers are not yet created, and you cannot perform deletion or other resource operations based on these IDs.</b> Pay the order corresponding to the returned OrderId first, and then call <a href="~~ListWuyingServer~~">ListWuyingServer</a> to confirm that the WUYING servers are created and check their current status.</para>
            /// </summary>
            [NameInMap("WuyingServerIdList")]
            [Validation(Required=false)]
            public List<string> WuyingServerIdList { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1CBAFFAB-B697-4049-A9B1-67E1FC5F****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
