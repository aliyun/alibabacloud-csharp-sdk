// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class ListContextModelsRequest : TeaModel {
        /// <summary>
        /// <para>The keyword used for fuzzy filtering. This parameter matches the name, display name, and description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>order</para>
        /// </summary>
        [NameInMap("keyword")]
        [Validation(Required=false)]
        public string Keyword { get; set; }

        /// <summary>
        /// <para>The keyword used for fuzzy filtering by name. This parameter matches only the name and does not match the description. It can be combined with the keyword parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>order</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The page number. The value starts from 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("page")]
        [Validation(Required=false)]
        public long? Page { get; set; }

        /// <summary>
        /// <para>Queries by reference relationship. Only ContextModel resources that reference the specified project in <c>sources</c> are returned. This parameter is used to check which ContextModel resources reference a specific project. <b>The value must be the full project name and is processed by exact match without fuzzy matching.</b> For example, if you specify <c>order-prod</c>, models that only reference <c>order-prod-canary</c> are not returned. The value must be a valid project name. Otherwise, a 400 error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou-app-logs</para>
        /// </summary>
        [NameInMap("projectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

        /// <summary>
        /// <para>The number of ContextModel resources to return on each page. Valid values: 1 to 1000.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("size")]
        [Validation(Required=false)]
        public long? Size { get; set; }

    }

}
