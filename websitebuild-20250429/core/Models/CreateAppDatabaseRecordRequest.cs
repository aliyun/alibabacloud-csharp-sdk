// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class CreateAppDatabaseRecordRequest : TeaModel {
        /// <summary>
        /// <para>The business ID of the target site. Use a site that the current account has permission to manage and that has standard CMS initialized.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WS20261215090000000001</para>
        /// </summary>
        [NameInMap("BizId")]
        [Validation(Required=false)]
        public string BizId { get; set; }

        /// <summary>
        /// <para>The idempotency token used to identify the same creation request. Keep the token and request content unchanged when you retry the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>catalog-001-create-01</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The record in JSON format. The fields must be included in the write whitelist.</para>
        /// </summary>
        [NameInMap("Record")]
        [Validation(Required=false)]
        public Dictionary<string, object> Record { get; set; }

        /// <summary>
        /// <para>The name of the site content table. Use lowercase table names. The available options depend on the operation. For example, products refers to the products table.</para>
        /// 
        /// <b>Example:</b>
        /// <para>products</para>
        /// </summary>
        [NameInMap("Table")]
        [Validation(Required=false)]
        public string Table { get; set; }

    }

}
