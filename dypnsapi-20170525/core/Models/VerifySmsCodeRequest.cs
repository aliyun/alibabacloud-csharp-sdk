// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dypnsapi20170525.Models
{
    public class VerifySmsCodeRequest : TeaModel {
        /// <summary>
        /// <para>The mobile phone number. This parameter is returned when the SMS verification code is obtained.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1321111****</para>
        /// </summary>
        [NameInMap("PhoneNumber")]
        [Validation(Required=false)]
        public string PhoneNumber { get; set; }

        /// <summary>
        /// <para>The verification code.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12****</para>
        /// </summary>
        [NameInMap("SmsCode")]
        [Validation(Required=false)]
        public string SmsCode { get; set; }

        /// <summary>
        /// <para>The SMS token.
        /// When you successfully call the operation for sending verification codes in the SMS verification code SDK, the end user receives an SMS verification code, and the SDK returns an SmsToken for SMS verification code validation. For Android clients, call the sendVerifyCode operation to send the verification code. For iOS clients, call the sendVerifyCodeWithTimeout operation to send the verification code. For more information, see <a href="https://help.aliyun.com/document_detail/400434.html">Integration overview</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sddsbvdbvjd****</para>
        /// </summary>
        [NameInMap("SmsToken")]
        [Validation(Required=false)]
        public string SmsToken { get; set; }

    }

}
