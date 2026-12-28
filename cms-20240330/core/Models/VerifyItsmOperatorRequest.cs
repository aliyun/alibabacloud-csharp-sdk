// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class VerifyItsmOperatorRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the contact in the CloudMonitor Event Center, which is used to look up the mobile phone number that receives the verification code based on the contact.</para>
        /// 
        /// <b>Example:</b>
        /// <para>11111111-2222-4333-8444-555555555555</para>
        /// </summary>
        [NameInMap("contactId")]
        [Validation(Required=false)]
        public string ContactId { get; set; }

        /// <summary>
        /// <para>The mobile phone number used for H5 verification. The number must be the same as the registered and verified mobile phone number of the contact. The country or region code is specified by <c>phoneCode</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>138****0000</para>
        /// </summary>
        [NameInMap("phone")]
        [Validation(Required=false)]
        public string Phone { get; set; }

        /// <summary>
        /// <para>The country code of the phone number, such as 86, 852, or 65. If this parameter is not specified or is set to 86, the number is considered a phone number in the Chinese mainland. If the value is not 86, the downstream service concatenates the number in the 00<country code><phone number> format.</para>
        /// 
        /// <b>Example:</b>
        /// <para>86</para>
        /// </summary>
        [NameInMap("phoneCode")]
        [Validation(Required=false)]
        public string PhoneCode { get; set; }

        /// <summary>
        /// <para>The H5 session credential in the event notification. This parameter must be passed together with <c>phone</c> when verification is performed by using a mobile phone number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[REDACTED JWT]</para>
        /// </summary>
        [NameInMap("session")]
        [Validation(Required=false)]
        public string Session { get; set; }

        /// <summary>
        /// <para>The workspace identifier of the CloudMonitor Event Center.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default-cms-1234567890123456-cn-hangzhou</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
