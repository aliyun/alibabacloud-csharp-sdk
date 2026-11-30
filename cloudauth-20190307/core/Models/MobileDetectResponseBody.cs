// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth20190307.Models
{
    public class MobileDetectResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code. A value of 200 indicates success, and other values indicate failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>969434DF-926B-4997-9881-4DE94E39F805</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The result information.</para>
        /// </summary>
        [NameInMap("ResultObject")]
        [Validation(Required=false)]
        public MobileDetectResponseBodyResultObject ResultObject { get; set; }
        public class MobileDetectResponseBodyResultObject : TeaModel {
            /// <summary>
            /// <para>The total number of billable calls in a single request.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("ChargeCount")]
            [Validation(Required=false)]
            public string ChargeCount { get; set; }

            /// <summary>
            /// <para>The verification result set.</para>
            /// </summary>
            [NameInMap("Items")]
            [Validation(Required=false)]
            public List<MobileDetectResponseBodyResultObjectItems> Items { get; set; }
            public class MobileDetectResponseBodyResultObjectItems : TeaModel {
                /// <summary>
                /// <para>The phone number location. This field is available only for plaintext phone numbers.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Anhui-Ma**</para>
                /// </summary>
                [NameInMap("Area")]
                [Validation(Required=false)]
                public string Area { get; set; }

                /// <summary>
                /// <para>The verification result. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: Active and available. </description></item>
                /// <item><description>2: Inactive or unavailable.</description></item>
                /// <item><description>3: No query results.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("BizCode")]
                [Validation(Required=false)]
                public string BizCode { get; set; }

                /// <summary>
                /// <para>The name of the carrier. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>CMCC: China Mobile. </description></item>
                /// <item><description>CUCC: China Unicom. </description></item>
                /// <item><description>CTCC: China Telecom.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>CMCC</para>
                /// </summary>
                [NameInMap("IspName")]
                [Validation(Required=false)]
                public string IspName { get; set; }

                /// <summary>
                /// <para>The phone number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>131********</para>
                /// </summary>
                [NameInMap("Mobile")]
                [Validation(Required=false)]
                public string Mobile { get; set; }

                /// <summary>
                /// <para>The verification details. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>101: Available number.</description></item>
                /// <item><description>102: Non-existent number.</description></item>
                /// <item><description>103: Service suspended. </description></item>
                /// <item><description>104: Silent number (inactive secondary numbers, new numbers, or non-smartphone users within the last six months). </description></item>
                /// <item><description>105: Risky number (powered off for a long time, voice service not activated, or users prone to complaints).</description></item>
                /// <item><description>301: No record found.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>101</para>
                /// </summary>
                [NameInMap("SubCode")]
                [Validation(Required=false)]
                public string SubCode { get; set; }

            }

        }

    }

}
