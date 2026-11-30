// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloudauth20190307.Models
{
    public class MobileOnlineStatusRequest : TeaModel {
        /// <summary>
        /// <para>The mobile phone number.</para>
        /// <list type="bullet">
        /// <item><description>If paramType is set to normal, specify the plaintext mobile phone number.</description></item>
        /// <item><description>If paramType is set to md5, specify the ciphertext mobile phone number.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>13665148158</para>
        /// </summary>
        [NameInMap("Mobile")]
        [Validation(Required=false)]
        public string Mobile { get; set; }

        /// <summary>
        /// <para>The parameter type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>normal: Not encrypted.</description></item>
        /// <item><description>md5: MD5 encrypted.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>normal</para>
        /// </summary>
        [NameInMap("ParamType")]
        [Validation(Required=false)]
        public string ParamType { get; set; }

    }

}
