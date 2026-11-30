// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth20190307.Models
{
    public class Id2MetaVerifyRequest : TeaModel {
        /// <summary>
        /// <para>The ID card number.</para>
        /// <para>Note: Only the numbers of second-generation resident identity cards and residence permits for Hong Kong, Macao, and Taiwan residents are supported.</para>
        /// <list type="bullet">
        /// <item><description><para>If you set paramType to normal, enter the ID card number in plaintext.</para>
        /// </description></item>
        /// <item><description><para>If you set paramType to md5, enter the first 6 digits of the ID card number in plaintext, the date of birth in ciphertext, and the last 4 digits of the ID card number in plaintext.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Plaintext: 429001********8211</para>
        /// <para>Ciphertext:</para>
        /// <para>42900132fa7bcd874161bea8ec8fd98f390ec98211</para>
        /// </summary>
        [NameInMap("IdentifyNum")]
        [Validation(Required=false)]
        public string IdentifyNum { get; set; }

        /// <summary>
        /// <para>The encryption method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>normal: plaintext without encryption</para>
        /// </description></item>
        /// <item><description><para>md5: MD5 encryption</para>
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
        /// <item><description><para>If you set paramType to normal, enter the name in plaintext.</para>
        /// </description></item>
        /// <item><description><para>If you set paramType to md5, enter the first character of the name in ciphertext and the rest of the name in plaintext.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Plaintext: Zhang San</para>
        /// <para>Ciphertext:</para>
        /// <para>6499fc7409049355527ef6a2ba5706b8San</para>
        /// </summary>
        [NameInMap("UserName")]
        [Validation(Required=false)]
        public string UserName { get; set; }

    }

}
