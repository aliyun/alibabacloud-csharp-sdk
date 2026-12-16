// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class DeleteTaskRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the task to delete. You can obtain the ID from the <c>PagingInfo.Tasks[].Id</c> field returned by the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListTasks">ListTasks</a> operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1234</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The workspace environment of the task. A value of <c>Prod</c> indicates the production environment, and a value of <c>Dev</c> indicates the development environment. Default value: <c>Prod</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Prod</para>
        /// </summary>
        [NameInMap("ProjectEnv")]
        [Validation(Required=false)]
        public string ProjectEnv { get; set; }

    }

}
