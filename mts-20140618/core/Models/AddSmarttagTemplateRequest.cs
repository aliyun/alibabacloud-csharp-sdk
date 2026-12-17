// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class AddSmarttagTemplateRequest : TeaModel {
        /// <summary>
        /// <para>The analysis types. You can select multiple types and separate them with commas (,). The following types are supported: </para>
        /// <remarks>
        /// <para>Make sure that the file to be analyzed contains the results of the selected analysis types. Otherwise, the query result may be empty. For example, if you select ocr as the analysis type but the uploaded image does not contain OCR results, an empty result is returned.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description><b>ocr</b>: recognizes labels from text in images.</description></item>
        /// <item><description><b>asr</b>: recognizes labels from audio speech.</description></item>
        /// <item><description><b>classification</b>: video categorization.</description></item>
        /// <item><description><b>shows</b>: recognizes TV shows in videos.</description></item>
        /// <item><description><b>face</b>: recognizes faces in videos or images.</description></item>
        /// <item><description><b>role</b>: recognizes character roles in videos.</description></item>
        /// <item><description><b>object</b>: recognizes objects in videos.</description></item>
        /// <item><description><b>tvstation</b>: recognizes TV station logos in videos.</description></item>
        /// <item><description><b>action</b>: recognizes action events in videos.</description></item>
        /// <item><description><b>emotion</b>: recognizes facial expressions in videos.</description></item>
        /// <item><description><b>landmark</b>: recognizes landmarks in videos.</description></item>
        /// <item><description><b>scene</b>: recognizes scenarios in videos.</description></item>
        /// <item><description><b>movieIp</b>: recognizes movie IPs in videos. This type is currently supported only in the China (Beijing) region.</description></item>
        /// <item><description><b>subtitle</b>: caption fetch feature.</description></item>
        /// </list>
        /// <para>The mapping between analysis types and billable items is as follows:</para>
        /// <remarks>
        /// <para>Fees are generated for the analysis types enabled by configuring the smart tagging feature through this operation. For billing standards, see <a href="https://help.aliyun.com/document_detail/299952.html">Billable items</a>.</para>
        /// </remarks>
        /// <list type="bullet">
        /// <item><description>Video categorization and structured labels: All analysis types except face, ocr, and asr belong to this billable item. Fees are not accumulated.</description></item>
        /// <item><description>Video face recognition: enabled when face is selected.</description></item>
        /// <item><description>Video text recognition labels: enabled when ocr is selected.</description></item>
        /// <item><description>Video speech recognition labels: enabled when asr is selected.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ocr</para>
        /// </summary>
        [NameInMap("AnalyseTypes")]
        [Validation(Required=false)]
        public string AnalyseTypes { get; set; }

        /// <summary>
        /// <para>The IDs of the face libraries used for recognition. You can select multiple IDs and separate them with commas (,). You can specify system face library IDs and custom face library IDs. The system face library IDs are as follows:</para>
        /// <list type="bullet">
        /// <item><description><b>celebrity</b>: celebrities.</description></item>
        /// <item><description><b>politician</b>: political figures.</description></item>
        /// <item><description><b>sensitive</b>: sensitive figures.</description></item>
        /// </list>
        /// <para>For custom face library IDs, see <a href="https://help.aliyun.com/document_detail/187777.html">Register custom faces</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>celebrity</para>
        /// </summary>
        [NameInMap("FaceCategoryIds")]
        [Validation(Required=false)]
        public string FaceCategoryIds { get; set; }

        /// <summary>
        /// <para>The parameters of the face algorithm in JSON string format. Currently, you can adjust the face detection threshold and face recognition threshold.</para>
        /// <list type="bullet">
        /// <item><description><para><b>faceDetThreshold</b>: the face detection threshold. The default value is 0.999. This parameter takes effect only for unknown face analysis.</para>
        /// </description></item>
        /// <item><description><para><b>faceRegThreshold</b>: the face recognition threshold. The default value is 0.9.</para>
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
        /// <para>The industry of the file to be analyzed. Default value: <b>common</b> (general industry). Select an appropriate industry so that the system can match the algorithm combinations suitable for the industry in the background. Valid values: </para>
        /// <list type="bullet">
        /// <item><description><b>microVideo</b>: short video industry.</description></item>
        /// <item><description><b>common</b>: general industry.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>common</para>
        /// </summary>
        [NameInMap("Industry")]
        [Validation(Required=false)]
        public string Industry { get; set; }

        /// <summary>
        /// <para>Specifies whether to set the template as the default template. If the template is set as the default template and no transcoding template is specified during transcoding, the default template is used. Valid values: <b>true</b> and <b>false</b>. Default value: <b>false</b>. An Alibaba Cloud account can have only one default template. An error is reported if you set multiple default templates.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IsDefault")]
        [Validation(Required=false)]
        public bool? IsDefault { get; set; }

        /// <summary>
        /// <para>The keyword tag configuration. The <b>type</b> field specifies the part-of-speech categories. You can select multiple categories and separate them with commas (,). The following categories are supported:</para>
        /// <list type="bullet">
        /// <item><description><para><b>name</b>: person name.</para>
        /// </description></item>
        /// <item><description><para><b>location</b>: location name.</para>
        /// </description></item>
        /// <item><description><para><b>organization</b>: organization name.</para>
        /// </description></item>
        /// <item><description><para><b>other</b>: other.</para>
        /// </description></item>
        /// </list>
        /// <remarks>
        /// <para>If KeywordConfig is not passed, the Keyword field is invalid (not a JSON string), KeywordsConfig does not contain the type field, or the type field is invalid, keywords of all types are returned by default.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;type&quot;: &quot;name,location,organization,other&quot; }</para>
        /// </summary>
        [NameInMap("KeywordConfig")]
        [Validation(Required=false)]
        public string KeywordConfig { get; set; }

        /// <summary>
        /// <para>The scope of knowledge graph information fields recognized in the returned tag results in Smart Tagging 2.0 and 2.0-custom modes. For more information about knowledge graph information, see <a href="https://help.aliyun.com/document_detail/356383.html">Knowledge graph fields in smart tagging operations</a>. If this parameter is not specified, is empty, or is invalid (not a JSON string), the following fields are returned by default:</para>
        /// <list type="bullet">
        /// <item><description><para>movie:</para>
        /// <list type="bullet">
        /// <item><description><para>name: the IP name.</para>
        /// </description></item>
        /// <item><description><para>alias: the IP alias.</para>
        /// </description></item>
        /// <item><description><para>chnl: the category.</para>
        /// </description></item>
        /// <item><description><para>genre: the genre.</para>
        /// </description></item>
        /// <item><description><para>country: the producing country or region.</para>
        /// </description></item>
        /// <item><description><para>language: the language.</para>
        /// </description></item>
        /// <item><description><para>releaseYear: the release year.</para>
        /// </description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>music:</para>
        /// <list type="bullet">
        /// <item><description>songName: the song name.</description></item>
        /// <item><description>artistName: the artist name.</description></item>
        /// <item><description>artistArea: the region of the artist, such as Chinese, Japanese, Korean, European and American, or other.</description></item>
        /// <item><description>albumName: the album name.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>person:</para>
        /// <list type="bullet">
        /// <item><description>name: the name.</description></item>
        /// <item><description>gender: the gender.</description></item>
        /// <item><description>citizenship: the citizenship.</description></item>
        /// <item><description>occupation: the occupation.</description></item>
        /// <item><description>classification: the classification.</description></item>
        /// <item><description>nationality: the nationality.</description></item>
        /// <item><description>birthPlace: the birthplace.</description></item>
        /// <item><description>birthDate: the birth date.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>landmark:</para>
        /// <list type="bullet">
        /// <item><description>name: the name.</description></item>
        /// <item><description>nameEn: the English name.</description></item>
        /// <item><description>description: the description.</description></item>
        /// <item><description>address: the address.</description></item>
        /// </list>
        /// </description></item>
        /// <item><description><para>item:</para>
        /// <list type="bullet">
        /// <item><description>brandName: the brand name.</description></item>
        /// <item><description>finegrainName: the fine-grained description.</description></item>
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
        /// <para>The IDs of the custom tag libraries used for recognition. You can select multiple IDs and separate them with commas (,).</para>
        /// 
        /// <b>Example:</b>
        /// <para>ab<em><b>cd,ef</b></em>hi</para>
        /// </summary>
        [NameInMap("LabelCustomCategoryIds")]
        [Validation(Required=false)]
        public string LabelCustomCategoryIds { get; set; }

        /// <summary>
        /// <para>The parameter settings for additional custom label libraries. Currently, only threshold settings are supported.
        /// {&quot;threshold&quot;: xxx}</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;threshold&quot;: 0.4}</para>
        /// </summary>
        [NameInMap("LabelCustomParamsConfig")]
        [Validation(Required=false)]
        public string LabelCustomParamsConfig { get; set; }

        /// <summary>
        /// <para>The tagging type. The following types are supported:</para>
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
        /// <para>The smart tagging version. Default value: 1.0. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>1.0: Smart Tagging 1.0.</para>
        /// </description></item>
        /// <item><description><para>2.0: Smart Tagging 2.0 (CPV tags).</para>
        /// </description></item>
        /// <item><description><para>2.0-custom: Smart Tagging 2.0-custom (custom model for CPV tags).</para>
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
        /// <para>The IDs of the landmark libraries used for recognition. You can select multiple IDs and separate them with commas (,). You can specify system landmark library IDs and custom landmark library IDs. The system landmark library IDs are as follows:</para>
        /// <list type="bullet">
        /// <item><description>common: general.</description></item>
        /// </list>
        /// <para>For custom landmark library IDs, see <a href="https://help.aliyun.com/document_detail/451182.html">Register custom entity photos</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>common</para>
        /// </summary>
        [NameInMap("LandmarkGroupIds")]
        [Validation(Required=false)]
        public string LandmarkGroupIds { get; set; }

        /// <summary>
        /// <para>The IDs of the object libraries used for recognition. You can select multiple IDs and separate them with commas (,). You can specify system object library IDs and custom object library IDs. The system object library IDs are as follows:</para>
        /// <list type="bullet">
        /// <item><description><para><b>general</b>: general.</para>
        /// </description></item>
        /// <item><description><para><b>item</b>: commodities.</para>
        /// </description></item>
        /// <item><description><para><b>weapon</b>: weapons.</para>
        /// </description></item>
        /// <item><description><para><b>animal</b>: animals.</para>
        /// </description></item>
        /// </list>
        /// <para>For custom object library IDs, see <a href="https://help.aliyun.com/document_detail/451180.html">Register custom entities</a>.</para>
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
        /// <para>The scenarios of the file to be analyzed. Select appropriate scenarios so that the system can match the applicable algorithm combinations in the background. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>search</b>: search scenario.</para>
        /// </description></item>
        /// <item><description><para><b>recommend</b>: recommendation scenario.</para>
        /// </description></item>
        /// <item><description><para>Default value: <b>search</b>.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>search</para>
        /// </summary>
        [NameInMap("Scene")]
        [Validation(Required=false)]
        public string Scene { get; set; }

        /// <summary>
        /// <para>The smart tagging template configuration, passed as a JSON string. Configuration items include the industry, scenarios, and analysis types. The passed configuration items overwrite the corresponding original configurations in the template.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Industry&quot;:&quot;common&quot;,&quot;Scene&quot;:&quot;search&quot;,&quot;AnalyseTypes&quot;:&quot;ocr,asr,nlp&quot;}</para>
        /// </summary>
        [NameInMap("TemplateConfig")]
        [Validation(Required=false)]
        public string TemplateConfig { get; set; }

        /// <summary>
        /// <para>The custom template name. The name can contain Chinese and English characters and must be up to 120 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>template-example-****</para>
        /// </summary>
        [NameInMap("TemplateName")]
        [Validation(Required=false)]
        public string TemplateName { get; set; }

    }

}
