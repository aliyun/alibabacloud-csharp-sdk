// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_dg20230914.Models
{
    public class AddDatabaseListRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. The client generates the token. The token must be unique across different requests, is case-sensitive, and can be up to 64 ASCII characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ETnLKlblzczshOTUbOCzxxxx</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The information about the databases to be added.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;host&quot;:&quot;127.0.0.1&quot;,&quot;port&quot;:&quot;3306&quot;,&quot;gatewayId&quot;:&quot;dg-xsdasdasdas****&quot;}]</para>
        /// </summary>
        [NameInMap("DatabaseString")]
        [Validation(Required=false)]
        public string DatabaseString { get; set; }

    }

}
