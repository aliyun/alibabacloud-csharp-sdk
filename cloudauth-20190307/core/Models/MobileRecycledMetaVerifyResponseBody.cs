// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth20190307.Models
{
    public class MobileRecycledMetaVerifyResponseBody : TeaModel {
        /// <summary>
        /// <para>The return code. A value of 200 indicates success, and other values indicate failure.
        /// Important</para>
        /// <list type="bullet">
        /// <item><description>This parameter indicates whether the API operation is called successfully. For more information about return codes, see Error codes.</description></item>
        /// <item><description>To view the business verification result, check the fields in ResultObject.</description></item>
        /// </list>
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
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>8FC3D6AC-9FED-4311-8DA7-C4BF47D9F260</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The returned result.</para>
        /// </summary>
        [NameInMap("ResultObject")]
        [Validation(Required=false)]
        public MobileRecycledMetaVerifyResponseBodyResultObject ResultObject { get; set; }
        public class MobileRecycledMetaVerifyResponseBodyResultObject : TeaModel {
            /// <summary>
            /// <para>The query result. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>1: A query result is found.</description></item>
            /// <item><description>3: No query result is found.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("BizCode")]
            [Validation(Required=false)]
            public string BizCode { get; set; }

            /// <summary>
            /// <para>The ISP name. China Mobile - CMCC; China Unicom - CUCC; China Telecom - CTCC.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CMCC</para>
            /// </summary>
            [NameInMap("IspName")]
            [Validation(Required=false)]
            public string IspName { get; set; }

            /// <summary>
            /// <para>The detailed verification result. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>101: The registration date is later than or equal to the activation date of the mobile phone number.</description></item>
            /// <item><description>102: The registration date is earlier than the activation date of the mobile phone number.</description></item>
            /// <item><description>103: The newly activated user is not yet synchronized.</description></item>
            /// <item><description>301: Data exception or deactivated user.</description></item>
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
