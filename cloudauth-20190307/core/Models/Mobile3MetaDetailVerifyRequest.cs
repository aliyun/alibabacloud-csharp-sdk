// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth20190307.Models
{
    public class Mobile3MetaDetailVerifyRequest : TeaModel {
        /// <summary>
        /// <para>The ID card number.</para>
        /// <para>Note: Only the numbers of the second-generation resident identity card and the residence permit for Hong Kong, Macao, and Taiwan residents are supported.</para>
        /// <list type="bullet">
        /// <item><description><para>If ParamType is set to normal, enter the plaintext ID card number.</para>
        /// </description></item>
        /// <item><description><para>If ParamType is set to md5, enter the ciphertext ID card number.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Plaintext: 429001********8211</para>
        /// <para>Ciphertext:</para>
        /// <para>32fa7bcd874161bea8ec8fd98f390ec9</para>
        /// </summary>
        [NameInMap("IdentifyNum")]
        [Validation(Required=false)]
        public string IdentifyNum { get; set; }

        /// <summary>
        /// <para>The mobile phone number.</para>
        /// <list type="bullet">
        /// <item><description><para>If ParamType is set to normal, enter the plaintext mobile phone number.</para>
        /// </description></item>
        /// <item><description><para>If ParamType is set to md5, enter the ciphertext mobile phone number.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Plaintext: 186****2055</para>
        /// <para>Ciphertext:</para>
        /// <para>849169cd3b20621c1c78bd61a11a4fc2</para>
        /// </summary>
        [NameInMap("Mobile")]
        [Validation(Required=false)]
        public string Mobile { get; set; }

        /// <summary>
        /// <para>The encryption method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>normal: no encryption for plaintext</para>
        /// </description></item>
        /// <item><description><para>md5: MD5 encryption</para>
        /// </description></item>
        /// <item><description><para>sm2: SM2 encryption</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>normal</para>
        /// </summary>
        [NameInMap("ParamType")]
        [Validation(Required=false)]
        public string ParamType { get; set; }

        /// <summary>
        /// <para>The name.</para>
        /// <list type="bullet">
        /// <item><description><para>If ParamType is set to normal, enter the plaintext name.</para>
        /// </description></item>
        /// <item><description><para>If ParamType is set to md5, enter the ciphertext name.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Plaintext: Zhang San</para>
        /// <para>Ciphertext:</para>
        /// <para>32fa7bcd874161bea8ec8fd98f390ec9</para>
        /// </summary>
        [NameInMap("UserName")]
        [Validation(Required=false)]
        public string UserName { get; set; }

    }

}
