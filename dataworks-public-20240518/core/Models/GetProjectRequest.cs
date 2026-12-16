// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetProjectRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the DataWorks workspace to query. You can obtain this ID from the <c>Id</c> parameter returned by the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/CreateProject">CreateProject</a> operation or the <c>PagingInfo.Projects[].Id</c> parameter returned by the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListProjects">ListProjects</a> operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

    }

}
