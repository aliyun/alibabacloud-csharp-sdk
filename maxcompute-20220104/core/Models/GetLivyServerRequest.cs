// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetLivyServerRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to refresh the access token of the Livy server. If you set this parameter to true, a new token is generated. If this parameter is omitted or set to false, the server is directly queried.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("refresh_token")]
        [Validation(Required=false)]
        public bool? RefreshToken { get; set; }

    }

}
