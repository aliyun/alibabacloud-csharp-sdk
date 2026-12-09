// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Elasticsearch20170613.Models
{
    public class DeleteSnapshotRepoRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. The client generates the token. The token must be unique across different requests and can be up to 64 ASCII characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5A2CFF0E-5718-45B5-9D4D-70B3FF****</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The referenced instance ID. For more information about the parameter, see <a href="https://help.aliyun.com/document_detail/178513.html">ListSnapshotReposByInstanceId</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>es-cn-n6w1rux8i000w****</para>
        /// </summary>
        [NameInMap("repoPath")]
        [Validation(Required=false)]
        public string RepoPath { get; set; }

    }

}
