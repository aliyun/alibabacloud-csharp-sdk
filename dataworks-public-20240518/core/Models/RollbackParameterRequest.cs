// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class RollbackParameterRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the parameter to roll back. You can obtain the ID from the <c>PagingInfo.Parameters[].Id</c> field in the response of the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListParameters">ListParameters</a> operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The historical version number to restore, which must be less than the current version number. You can obtain the version number from the <c>PagingInfo.ParameterVersion[].Version</c> field in the response of the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListParameterVersions">ListParameterVersions</a> operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("RollbackVersion")]
        [Validation(Required=false)]
        public int? RollbackVersion { get; set; }

    }

}
