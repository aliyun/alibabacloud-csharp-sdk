// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class UpdateSmarttagTemplateRequest : TeaModel {
        /// <summary>
        /// <para>The analysis types. You can specify multiple types and separate them with commas (,). Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>ocr</b>: recognizes labels from text in images.</para>
        /// </description></item>
        /// <item><description><para><b>asr</b>: recognizes labels from audio speech.</para>
        /// </description></item>
        /// <item><description><para><b>classification</b>: video categorization.</para>
        /// </description></item>
        /// <item><description><para><b>shows</b>: recognizes TV shows in videos.</para>
        /// </description></item>
        /// <item><description><para><b>face</b>: recognizes faces in videos.</para>
        /// </description></item>
        /// <item><description><para><b>role</b>: recognizes character roles in videos.</para>
        /// </description></item>
        /// <item><description><para><b>object</b>: recognizes objects in videos.</para>
        /// </description></item>
        /// <item><description><para><b>tvstation</b>: recognizes TV station logos in videos.</para>
        /// </description></item>
        /// <item><description><para><b>action</b>: recognizes actions and events in videos.</para>
        /// </description></item>
        /// <item><description><para><b>emotion</b>: recognizes facial expressions in videos.</para>
        /// </description></item>
        /// <item><description><para><b>landmark</b>: recognizes landmarks in videos.</para>
        /// </description></item>
        /// <item><description><para><b>scene</b>: recognizes scenarios in videos.</para>
        /// </description></item>
        /// <item><description><para><b>movielp</b>: recognizes movie IPs in videos.</para>
        /// </description></item>
        /// <item><description><para><b>subtitle</b>: the caption fetch feature.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>ocr,asr</para>
        /// </summary>
        [NameInMap("AnalyseTypes")]
        [Validation(Required=false)]
        public string AnalyseTypes { get; set; }

        /// <summary>
        /// <para>The IDs of the face libraries used for recognition. You can specify multiple IDs and separate them with commas (,). You can specify system face library IDs and custom face library IDs. The system face library IDs are as follows:</para>
        /// <list type="bullet">
        /// <item><description><b>celebrity</b>: celebrities.</description></item>
        /// <item><description><b>politician</b>: politicians.</description></item>
        /// <item><description><b>sensitive</b>: sensitive figures.</description></item>
        /// </list>
        /// <para>Default value: <b>celebrity</b>, <b>politician</b>, and <b>sensitive</b>.</para>
        /// <remarks>
        /// <para>For more information about custom face library IDs, see <a href="https://help.aliyun.com/document_detail/187777.html">Custom face API description</a>.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>celebrity</para>
        /// </summary>
        [NameInMap("FaceCategoryIds")]
        [Validation(Required=false)]
        public string FaceCategoryIds { get; set; }

        /// <summary>
        /// <para>The parameters for the face algorithm in JSON string format. Currently, the face detection threshold and face recognition threshold are supported.</para>
        /// <list type="bullet">
        /// <item><description><para><b>faceDetThreshold</b>: the face detection threshold. Default value: 0.999. This parameter takes effect only for unknown face analysis.</para>
        /// </description></item>
        /// <item><description><para><b>faceRegThreshold</b>: the face recognition threshold. Default value: 0.9.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{ &quot;faceDetThreshold&quot;:0.999, &quot;faceRegThreshold&quot;:0.9 }</para>
        /// </summary>
        [NameInMap("FaceCustomParamsConfig")]
        [Validation(Required=false)]
        public string FaceCustomParamsConfig { get; set; }

        /// <summary>
        /// <para>The industry of the file to be analyzed. Default value: <b>common</b> (general industry). Select an appropriate industry so that the system can match the algorithm combination applicable to the industry in the background. Valid values: </para>
        /// <list type="bullet">
        /// <item><description><b>microVideo</b>: short video industry.</description></item>
        /// <item><description><b>common</b>: general industry.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>common</para>
        /// </summary>
        [NameInMap("Industry")]
        [Validation(Required=false)]
        public string Industry { get; set; }

        /// <summary>
        /// <para>Specifies whether the template is the default template. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: yes.</description></item>
        /// <item><description><b>false</b>: no.</description></item>
        /// </list>
        /// <para>Default value: <b>false</b>. A user can have only one default template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IsDefault")]
        [Validation(Required=false)]
        public bool? IsDefault { get; set; }

        /// <summary>
        /// <para>The keyword tag configuration. The type parameter specifies the part-of-speech categories. You can specify multiple categories and separate them with commas (,). Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>name: person name</para>
        /// </description></item>
        /// <item><description><para>location: location name</para>
        /// </description></item>
        /// <item><description><para>organization: organization name</para>
        /// </description></item>
        /// <item><description><para>other: other</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>If KeywordConfig is not passed, the Keyword field is invalid (not a JSON string), KeywordsConfig does not contain the type field, or the type field is invalid, keywords of all types are returned by default.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>{ &quot;type&quot;: &quot;name,location,organization,other&quot; }</para>
        /// </summary>
        [NameInMap("KeywordConfig")]
        [Validation(Required=false)]
        public string KeywordConfig { get; set; }

        /// <summary>
        /// <para>The field scope of the knowledge graph information recognized in the returned tag results in Smart Tag 2.0 and 2.0-custom modes. For more information about the knowledge graph, see <a href="https://help.aliyun.com/document_detail/356383.html">Description of knowledge graph fields in smart tag operations</a>. If this parameter is not specified, is empty, or is invalid (not a JSON string), the following fields are returned by default:</para>
        /// <list type="bullet">
        /// <item><description><para>movie:</para>
        /// <list type="bullet">
        /// <item><description><para>name: IP name</para>
        /// </description></item>
        /// <item><description><para>alias: IP alias</para>
        /// </description></item>
        /// <item><description><para>chnl: category</para>
        /// </description></item>
        /// <item><description><para>genre: genre</para>
        /// </description></item>
        /// <item><description><para>country: producing country or region</para>
        /// </description></item>
        /// <item><description><para>language: language</para>
        /// </description></item>
        /// <item><description><para>releaseYear: release year</para>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>music:</para>
        /// <list type="bullet">
        /// <item><description>songName: song name</description></item>
        /// <item><description>artistName: artist name</description></item>
        /// <item><description>artistArea: artist region, such as Chinese, Japanese, Korean, European and American, or other</description></item>
        /// <item><description>albumName: album name</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>person:</para>
        /// <list type="bullet">
        /// <item><description>name: name</description></item>
        /// <item><description>gender: gender</description></item>
        /// <item><description>citizenship: nationality</description></item>
        /// <item><description>occupation: occupation</description></item>
        /// <item><description>classification: category</description></item>
        /// <item><description>nationality: ethnicity</description></item>
        /// <item><description>birthPlace: birthplace</description></item>
        /// <item><description>birthDate: date of birth</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>landmark:</para>
        /// <list type="bullet">
        /// <item><description>name: name</description></item>
        /// <item><description>nameEn: English name</description></item>
        /// <item><description>description: description</description></item>
        /// <item><description>address: address</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>item:</para>
        /// <list type="bullet">
        /// <item><description>brandName: brand</description></item>
        /// <item><description>finegrainName: fine-grained description</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{ &quot;movie&quot;:&quot;name,alias,chnl,genre&quot;, &quot;music&quot;:&quot;songName,artistName&quot;, &quot;person&quot;:&quot;name,gender&quot; }</para>
        /// </summary>
        [NameInMap("KnowledgeConfig")]
        [Validation(Required=false)]
        public string KnowledgeConfig { get; set; }

        /// <summary>
        /// <para>The tagging type. Default value: <b>auto</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>auto</b>: machine tagging.</para>
        /// </description></item>
        /// <item><description><para><b>hmi</b>: human-machine collaboration.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>hmi</para>
        /// </summary>
        [NameInMap("LabelType")]
        [Validation(Required=false)]
        public string LabelType { get; set; }

        /// <summary>
        /// <para>The smart tag version. Default value: 1.0. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>1.0: Smart Tag 1.0.</para>
        /// </description></item>
        /// <item><description><para>2.0: Smart Tag 2.0 (CPV tags).</para>
        /// </description></item>
        /// <item><description><para>2.0-custom: Smart Tag 2.0-custom (custom model for CPV tags).</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1.0</para>
        /// </summary>
        [NameInMap("LabelVersion")]
        [Validation(Required=false)]
        public string LabelVersion { get; set; }

        /// <summary>
        /// <para>The IDs of the landmark libraries used for recognition. You can specify multiple IDs and separate them with commas (,). You can specify system landmark library IDs and custom landmark library IDs. The system landmark library IDs are as follows:</para>
        /// <list type="bullet">
        /// <item><description><para><b>common</b>: general.</para>
        /// </description></item>
        /// <item><description><para>For more information about custom landmark library IDs, see the description of the <a href="https://help.aliyun.com/document_detail/451182.html">Register custom entity photo</a> operation.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>common</para>
        /// </summary>
        [NameInMap("LandmarkGroupIds")]
        [Validation(Required=false)]
        public string LandmarkGroupIds { get; set; }

        /// <summary>
        /// <para>The IDs of the object libraries used for recognition. You can specify multiple IDs and separate them with commas (,). You can specify system object library IDs and custom object library IDs. The system object library IDs are as follows:</para>
        /// <list type="bullet">
        /// <item><description><para><b>general</b>: general.</para>
        /// </description></item>
        /// <item><description><para><b>item</b>: commodities.</para>
        /// </description></item>
        /// <item><description><para><b>weapon</b>: weapons.</para>
        /// </description></item>
        /// <item><description><para><b>animal</b>: animals.</para>
        /// </description></item>
        /// <item><description><para>For more information about custom object library IDs, see the description of the <a href="https://help.aliyun.com/document_detail/451180.html">Register custom entity</a> operation.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>general,item,weapon,animal</para>
        /// </summary>
        [NameInMap("ObjectGroupIds")]
        [Validation(Required=false)]
        public string ObjectGroupIds { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The scenario. Select an appropriate scenario so that the system can match the applicable algorithm combination in the background. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>search</b>: search scenario.</para>
        /// </description></item>
        /// <item><description><para><b>recommend</b>: recommendation scenario.</para>
        /// </description></item>
        /// <item><description><para>Default value: <b>search</b>.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>search</para>
        /// </summary>
        [NameInMap("Scene")]
        [Validation(Required=false)]
        public string Scene { get; set; }

        /// <summary>
        /// <para>The smart tag template configuration in JSON character string format. Configuration items include the industry, scenarios, and analysis types. The passed configuration items overwrite the corresponding original configurations in the template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Industry&quot;:&quot;common&quot;,&quot;Scene&quot;:&quot;search&quot;,&quot;AnalyseTypes&quot;:&quot;ocr,asr,nlp&quot;}</para>
        /// </summary>
        [NameInMap("TemplateConfig")]
        [Validation(Required=false)]
        public string TemplateConfig { get; set; }

        /// <summary>
        /// <para>The template ID. You can obtain the ID from the response parameters of the <a href="https://help.aliyun.com/document_detail/187759.html">Add template</a> operation.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>05de22f255284c7a8d2aab535dde****</para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public string TemplateId { get; set; }

        /// <summary>
        /// <para>The custom template name. The name can contain Chinese and English characters and must be up to 120 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>template-example-****</para>
        /// </summary>
        [NameInMap("TemplateName")]
        [Validation(Required=false)]
        public string TemplateName { get; set; }

    }

}
