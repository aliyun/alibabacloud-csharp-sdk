// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class CreateInventoryJobRequest : TeaModel {
        /// <summary>
        /// <para>The JSON string of the inventory parameters.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Parameter</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>instanceIds</c></td>
        /// <td><c>List&lt;Integer&gt;</c></td>
        /// <td>No</td>
        /// <td>The list of instance IDs selected for the inventory.</td>
        /// </tr>
        /// <tr>
        /// <td><c>dbIds</c></td>
        /// <td><c>List&lt;Integer&gt;</c></td>
        /// <td>No</td>
        /// <td>The list of database IDs selected for the inventory.</td>
        /// </tr>
        /// <tr>
        /// <td><c>tableIds</c></td>
        /// <td><c>Map&lt;Integer, List&lt;String&gt;&gt;</c></td>
        /// <td>No</td>
        /// <td>The list of tables selected for the inventory. The key is the database ID, and the value is the list of table names in the database.</td>
        /// </tr>
        /// </tbody></table>
        /// 
        /// <b>Example:</b>
        /// <para>{
        ///     &quot;instanceIds&quot;: [1],
        ///     &quot;dbIds&quot;: [2],
        ///     &quot;tableIds&quot;: {
        ///         &quot;3&quot;: [
        ///             &quot;table&quot;
        ///         ]
        ///     }
        /// }</para>
        /// </summary>
        [NameInMap("Param")]
        [Validation(Required=false)]
        public string Param { get; set; }

    }

}
