// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class QueryRcsSignMenuByVersionRequest : TeaModel {
        /// <summary>
        /// <para>The menu version.</para>
        /// <remarks>
        /// <para>You can only query the most recently submitted version, as well as versions that are partially or fully effective.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RCS_MENU_123410123</para>
        /// </summary>
        [NameInMap("RcsMenuVersion")]
        [Validation(Required=false)]
        public string RcsMenuVersion { get; set; }

        /// <summary>
        /// <para>The name of the text message signature.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud</para>
        /// </summary>
        [NameInMap("SignName")]
        [Validation(Required=false)]
        public string SignName { get; set; }

    }

}
