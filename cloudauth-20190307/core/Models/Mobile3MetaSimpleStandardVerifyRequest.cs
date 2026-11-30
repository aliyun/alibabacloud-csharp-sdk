// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth20190307.Models
{
    public class Mobile3MetaSimpleStandardVerifyRequest : TeaModel {
        /// <summary>
        /// <para>The ID card number.</para>
        /// <list type="bullet">
        /// <item><description>If paramType is set to normal, specify the plaintext ID card number.</description></item>
        /// <item><description>If paramType is set to md5, specify the ciphertext ID card number.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>429001********8211</para>
        /// </summary>
        [NameInMap("IdentifyNum")]
        [Validation(Required=false)]
        public string IdentifyNum { get; set; }

        /// <summary>
        /// <para>The mobile phone number.</para>
        /// <list type="bullet">
        /// <item><description>If paramType is set to normal, specify the plaintext mobile phone number.</description></item>
        /// <item><description>If paramType is set to md5, specify the ciphertext mobile phone number.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>130********</para>
        /// </summary>
        [NameInMap("Mobile")]
        [Validation(Required=false)]
        public string Mobile { get; set; }

        /// <summary>
        /// <para>The parameter type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>normal: No encryption.</description></item>
        /// <item><description>md5: MD5 encryption.</description></item>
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
        /// <item><description>If paramType is set to normal, specify the plaintext name.</description></item>
        /// <item><description>If paramType is set to md5, specify the ciphertext name.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Zhang*</para>
        /// </summary>
        [NameInMap("UserName")]
        [Validation(Required=false)]
        public string UserName { get; set; }

    }

}
