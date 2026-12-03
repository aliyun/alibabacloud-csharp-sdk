// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dypnsapi20170525.Models
{
    public class VerifyPhoneWithTokenRequest : TeaModel {
        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The phone number to be verified.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1380000****</para>
        /// </summary>
        [NameInMap("PhoneNumber")]
        [Validation(Required=false)]
        public string PhoneNumber { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The phone number verification token obtained from JSSDK. The validity period and usage limits of the token are as follows:</para>
        /// <list type="bullet">
        /// <item><description>China Telecom: 10 minutes, can be used only once.</description></item>
        /// <item><description>China Unicom: 30 minutes, can be used only once.</description></item>
        /// <item><description>China Mobile: 2 minutes, can be used only once.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Dfafdafad542****</para>
        /// </summary>
        [NameInMap("SpToken")]
        [Validation(Required=false)]
        public string SpToken { get; set; }

    }

}
